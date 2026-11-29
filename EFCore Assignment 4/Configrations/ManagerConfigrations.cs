using EFCore_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Assignment_4.Configrations
{
    internal class ManagerConfigrations : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).UseIdentityColumn(1, 1);
            builder.Property(m => m.FullName).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(100);
            builder.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(m => m.HireDate).HasColumnType("date").HasDefaultValueSql("GETDATE()");

            builder.HasData(
                    new Manager { Id = 1, FullName = "Khaled Hassan", Email = "khaled.hassan@nationalbank.com", PhoneNumber = "01001112233", HireDate = new DateTime(2015, 3, 1) },
                    new Manager { Id = 2, FullName = "Sara Mahmoud", Email = "sara.mahmoud@nationalbank.com", PhoneNumber = "01002223344", HireDate = new DateTime(2018, 9, 15) },
                    new Manager { Id = 3, FullName = "Omar Fathy", Email = "omar.fathy@nationalbank.com", PhoneNumber = "01003334455", HireDate = new DateTime(2020, 1, 10) }
            );
        }
    }
}
