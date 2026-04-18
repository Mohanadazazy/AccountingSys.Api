using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.Domain.DAL.Abstraction;
using AccountingSys.Domain.DTOs;
using AccountingSys.Domain.Models;

namespace AccountingSys.BLL.Services
{
    public class AccountService
    {
        private readonly IAccountRepository accountRepository;
        private readonly IUnitOfWork unitOfWork;

        public AccountService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<AccountDto>> GetAllAccountsAsync()
        {
            var accounts = await unitOfWork.Accounts.GetAllAsync();
            return accounts.Select(Map);
        }

        public async Task<AccountDto?> GetByCodeAsync(string code)
        {
            var account = await unitOfWork.Accounts.GetByCodeAsync(code);
            return account is null ? null : Map(account);
        }

        public async Task<AccountDto> CreateAsync(CreateAccountRequest req)
        {
            if (!Enum.TryParse<AccountType>(req.Type, true, out var type))
                throw new ArgumentException($"Invalid account type: '{req.Type}'. " +
                    $"Valid values: {string.Join(", ", Enum.GetNames<AccountType>())}.");

            // ── 1. Validate code format against account type ───────────────────────
            var (codeValid, codeError) = AccountCodeScheme.Validate(req.Code, type);
            if (!codeValid)
                throw new ArgumentException(codeError);

            // ── 2. Infer type from code if not provided (convenience) ─────────────
            //    Also double-check: if caller said type=Liability but code starts with 1, reject.
            var inferredType = AccountCodeScheme.ResolveType(req.Code);
            if (inferredType is not null && inferredType != type)
                throw new ArgumentException(
                    $"Code '{req.Code}' implies type '{inferredType}' " +
                    $"but you specified '{type}'. They must match.");

            // ── 3. Check duplicate ────────────────────────────────────────────────
            if (await unitOfWork.Accounts.GetByCodeAsync(req.Code) is not null)
                throw new InvalidOperationException($"Account '{req.Code}' already exists.");

            // ── 4. Validate parent relationship ───────────────────────────────────
            if (req.ParentCode is not null)
            {
                var parent = await unitOfWork.Accounts.GetByCodeAsync(req.ParentCode)
                    ?? throw new KeyNotFoundException($"Parent account '{req.ParentCode}' not found.");

                // Parent must belong to the same account type family
                if (parent.Type != type)
                    throw new ArgumentException(
                        $"Parent account '{req.ParentCode}' is of type '{parent.Type}' " +
                        $"but child is '{type}'. Parent and child must share the same type.");

                // Child code must extend the parent code (depth check)
                var (pcValid, pcError) = AccountCodeScheme.ValidateParentChild(req.ParentCode, req.Code);
                if (!pcValid)
                    throw new ArgumentException(pcError);

                parent.IsLeaf = false;
                unitOfWork.Accounts.UpdateAsync(parent);
            }

            var account = new Account
            {
                Code = req.Code,
                Name = req.Name,
                ParentCode = req.ParentCode,
                Type = type,
                IsLeaf = true
            };

            await unitOfWork.Accounts.AddAsync(account);
            await unitOfWork.SaveChangesAsync();
            return Map(account);
        }

        public async Task<AccountDto> CreateFromCodeAsync(CreateAccountRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Type))
            {
                var inferred = AccountCodeScheme.ResolveType(req.Code)
                    ?? throw new ArgumentException(
                        $"Cannot infer account type from code '{req.Code}'. " +
                        "Ensure the code starts with 1=Asset, 2=Liability, 3=Equity, 4=Revenue, 5=Expense.");

                req = req with { Type = inferred.ToString() };
            }

            return await CreateAsync(req);
        }
    

        public async Task DeleteAsync(string code)
        {
            var account = await unitOfWork.Accounts.GetByCodeAsync(code)
                ?? throw new KeyNotFoundException($"Account {code} not found.");
            if (!account.IsLeaf)
                throw new InvalidOperationException("Cannot delete a parent account.");
            await unitOfWork.Accounts.DeleteAsync(code);
            await unitOfWork.SaveChangesAsync();
        }
        private static AccountDto Map(Account a) =>
        new(a.Code, a.Name, a.ParentCode, a.Type.ToString(), a.IsLeaf);
    }
}
