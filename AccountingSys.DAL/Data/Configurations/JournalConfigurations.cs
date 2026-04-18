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
    internal class JournalConfigurations : IEntityTypeConfiguration<Journal>
    {
        public void Configure(EntityTypeBuilder<Journal> builder)
        {
            builder.HasKey(j => j.Id);
            
            builder.HasIndex(j => j.JournalNo).IsUnique();
            
            builder.Property(j => j.JournalNo)
               .HasMaxLength(50)
               .IsRequired();
            
            builder.Property(j => j.Date)
               .HasColumnType("date")
               .IsRequired();
            
            builder.Property(j => j.Description)
               .HasMaxLength(500);
            
            builder.Property(j => j.IsPosted)
                .IsRequired()
                .HasDefaultValue(false);

        }
    }
}
