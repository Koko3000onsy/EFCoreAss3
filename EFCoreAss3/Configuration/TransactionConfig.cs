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
    public class TransactionConfig : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.TransactionDate).IsRequired();
            builder.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            builder.Property(t => t.TransactionType).IsRequired().HasMaxLength(20);
            builder.HasOne(t=>t.Account)
                .WithMany(a=>a.Transactions)
                .HasForeignKey(t=>t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
