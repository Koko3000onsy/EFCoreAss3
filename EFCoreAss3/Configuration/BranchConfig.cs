using EFCoreAss3.Modals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAss3.Configuration
{
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Code).IsRequired().HasMaxLength(10);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Address).HasMaxLength(200);
            builder.Property(b => b.PhoneNumber).HasMaxLength(15);
            builder.HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey< Manager > (m => m.BranchId);
        }
    }
}
