using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccountingSys.DAL.Data.Configurations
{
    internal class JournalLineConfigurations : IEntityTypeConfiguration<JournalLine>
    {
        public void Configure(EntityTypeBuilder<JournalLine> builder)
        {
            builder.HasKey(L => L.Id);

            builder.Property(L => L.Debit)
                .HasColumnType("decimal(18,2)")
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(l => l.Credit)
                .HasColumnType("decimal(18,2)")
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(L => L.AccountCode)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(L => L.CostCenter)
                .HasMaxLength(100);

            builder.Property(L => L.Explanation)
                .HasMaxLength(500);

            builder.HasOne(L => L.Journal)
                .WithMany(J => J.Lines)
                .HasForeignKey(L => L.JournalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(L => L.Account)
                .WithMany(A => A.JournalLine)
                .HasForeignKey(L => L.AccountCode)
                .HasPrincipalKey(A => A.Code)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
