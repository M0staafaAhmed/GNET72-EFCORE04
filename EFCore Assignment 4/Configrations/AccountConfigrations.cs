using EFCore_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Assignment_4.Configrations
{
    internal class AccountConfigrations : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.AccountNumber);
            builder.Property(a => a.AccountNumber).HasMaxLength(20);
            builder.Property(a => a.CurrentBalance).HasPrecision(18, 2);
            builder.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
            builder.Property(a => a.OpeningDate).HasColumnType("date").HasDefaultValueSql("GETDATE()");

            builder.HasOne(a => a.Branch)
                   .WithMany(b => b.Accounts)
                   .HasForeignKey(a => a.BranchCode)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
