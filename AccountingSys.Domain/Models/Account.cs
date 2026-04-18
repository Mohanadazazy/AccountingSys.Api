using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSys.Domain.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? ParentCode { get; set; }
        public AccountType Type { get; set; }
        public bool IsLeaf { get; set; }
        public Account? Parent { get; set; }
        public ICollection<Account> Children { get; set; } = new List<Account>();
        public ICollection<JournalLine> JournalLine { get; set; } = new List<JournalLine>();
    }

    public enum AccountType
    {
        Asset, Liability, Equity, Revenue, Expense
    }
}
