using EFCore_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Assignment_4.Configrations
{
    internal class BarnchConfigrations : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);
            builder.Property(b => b.Code).HasMaxLength(10);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(200);
            builder.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.ToTable(t => t.HasCheckConstraint("CK_Branch_PhoneNumber", "PhoneNumber LIKE '01%' AND LEN(PhoneNumber) >= 10 AND LEN(PhoneNumber) <= 20"));

            builder.HasOne(b => b.Manager)
                   .WithOne(m => m.Branch)
                   .HasForeignKey<Branch>(b => b.ManagerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
               new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "10 Tahrir Square, Cairo", PhoneNumber = "0227771111", ManagerId = 1 },
               new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "25 Corniche Road, Alexandria", PhoneNumber = "0345552222", ManagerId = 2 },
               new Branch { Code = "GIZ-01", Name = "Giza Branch", Address = "7 Pyramids Street, Giza", PhoneNumber = "0233333333", ManagerId = 3 }
           );
        }
    }
}
