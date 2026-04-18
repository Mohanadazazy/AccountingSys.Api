using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSys.Domain.Models
{
    public static class AccountCodeScheme
    {
        private static readonly Dictionary<AccountType, string> Prefixes = new()
    {
        { AccountType.Asset,     "1" },
        { AccountType.Liability, "2" },
        { AccountType.Equity,    "3" },
        { AccountType.Revenue,   "4" },
        { AccountType.Expense,   "5" },
    };

        // Reverse lookup: "1" → Asset, "2" → Liability …
        private static readonly Dictionary<string, AccountType> PrefixToType =
            Prefixes.ToDictionary(kv => kv.Value, kv => kv.Key);

        /// <summary>Returns the expected prefix digit for a given account type.</summary>
        public static string GetPrefix(AccountType type) => Prefixes[type];

        /// <summary>
        /// Resolves the AccountType from a code string.
        /// Returns null if the code does not start with a known prefix.
        /// </summary>
        public static AccountType? ResolveType(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            var firstDigit = code[0].ToString();
            return PrefixToType.TryGetValue(firstDigit, out var type) ? type : null;
        }

        /// <summary>
        /// Validates that the code starts with the correct prefix for its type
        /// and that it is numeric-only.
        /// </summary>
        public static (bool IsValid, string? Error) Validate(string code, AccountType type)
        {
            if (string.IsNullOrWhiteSpace(code))
                return (false, "Account code cannot be empty.");

            if (!code.All(char.IsDigit))
                return (false, $"Account code '{code}' must contain digits only.");

            var expected = GetPrefix(type);
            if (!code.StartsWith(expected))
                return (false,
                    $"Account code '{code}' is invalid for type '{type}'. " +
                    $"Codes for {type} accounts must start with '{expected}' " +
                    $"(e.g. {expected}000, {expected}100, {expected}110).");

            if (code.Length < 4)
                return (false, $"Account code '{code}' is too short. Minimum 4 digits.");

            return (true, null);
        }

        /// <summary>
        /// Validates that the child code is consistent with the parent code.
        /// The child must share the parent's prefix at the same digit depth.
        /// Example: parent=1000, child=1100 ✓ | child=2100 ✗
        /// </summary>
        public static (bool IsValid, string? Error) ValidateParentChild(string parentCode, string childCode)
        {
            if (!childCode.StartsWith(parentCode[0].ToString()))
                return (false,
                    $"Child code '{childCode}' must belong to the same account type as parent '{parentCode}'. " +
                    $"Both must start with '{parentCode[0]}'.");

            if (childCode.Length <= parentCode.Length)
                return (false,
                    $"Child code '{childCode}' must be longer (more specific) than parent code '{parentCode}'.");

            return (true, null);
        }
    }
}
