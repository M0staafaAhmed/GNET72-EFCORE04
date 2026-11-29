using EFCore_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Assignment_4.Configrations
{
    internal class CustomerConfigrations : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).UseIdentityColumn(1, 1);
            builder.Property(c => c.FullName).IsRequired().HasMaxLength(100);
            builder.Property(c => c.NationalId).IsRequired().HasMaxLength(20);
            builder.HasIndex(c => c.NationalId).IsUnique();
            builder.Property(c => c.DateOfBirth).HasColumnType("date");
            builder.Property(c => c.Email).IsRequired().HasMaxLength(100);
            builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(c => c.Address).IsRequired().HasMaxLength(200);
            builder.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);

            builder.ToTable(t => t.HasCheckConstraint("CK_Customer_PhoneNumber", "PhoneNumber LIKE '01%' AND LEN(PhoneNumber) >= 10 AND LEN(PhoneNumber) <= 20"));

            builder.ToTable(t => t.HasCheckConstraint("CK_Customer_Email", "Email LIKE '%@%.%'"));
        }
    }
}
