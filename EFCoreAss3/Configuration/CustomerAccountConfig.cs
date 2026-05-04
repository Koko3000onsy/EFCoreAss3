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
    public class CustomerAccountConfig : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(ca =>new { ca.CustomerId ,ca.AccountId } );
            builder.Property(ca => ca.CustomerId).IsRequired();
            builder.Property(ca => ca.AccountId).IsRequired();
            builder.HasOne(ca=>ca.Customer)
                   .WithMany(c=>c.CustomerAccounts)
                   .HasForeignKey(ca => ca.CustomerId);
            builder.HasOne(ca => ca.Account)
                   .WithMany(a => a.CustomerAccounts)
                   .HasForeignKey(ca => ca.AccountId);


        }
    }
}
