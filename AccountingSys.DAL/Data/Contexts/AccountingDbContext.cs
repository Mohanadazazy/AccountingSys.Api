using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountingSys.DAL.Data.Contexts
{
    public class AccountingDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Journal> Journals { get; set; }
        public DbSet<JournalLine> JournalLines { get; set; }

        public AccountingDbContext(DbContextOptions<AccountingDbContext> option) : base(option)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountingDbContext).Assembly);
        }


    }
}
