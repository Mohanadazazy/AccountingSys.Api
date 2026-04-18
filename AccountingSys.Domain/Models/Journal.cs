using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSys.Domain.Models
{
    public class Journal
    {
        public int Id { get; set; }
        public string JournalNo { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty ;
        public bool IsPosted { get; set; }

        public ICollection<JournalLine> Lines { get; set; } = new List<JournalLine>();
    }

    public class JournalLine
    {
        public int Id { get; set; }
        public int JournalId { get; set; }
        public string AccountCode { get; set; } = null!;
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? CostCenter { get; set; }
        public string? Explanation { get; set; }

        public Journal Journal { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }
}
