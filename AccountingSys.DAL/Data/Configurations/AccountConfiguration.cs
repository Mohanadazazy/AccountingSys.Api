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
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(A => A.Id);

            builder.HasIndex(A => A.Code).IsUnique();

            builder.Property(A => A.Code)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(A => A.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(A => A.ParentCode)
                .HasMaxLength(20);

            builder.Property(A => A.Type)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(A => A.IsLeaf)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasOne(A => A.Parent)
                .WithMany(A => A.Children)
                .HasForeignKey(A => A.ParentCode)
                .HasPrincipalKey(A => A.Code)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
