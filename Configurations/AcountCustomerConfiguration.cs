using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations
{
    internal class AcountCustomerConfiguration: IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {

            builder.HasKey(ac =>
          new { ac.CustomerId, ac.AccountId }
            );
            builder.Property(ac => ac.OwnershipType).HasMaxLength(30);


            builder.HasOne(ac => ac.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ac => ac.CustomerId);

            builder.HasOne(ac => ac.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ac => ac.AccountId);
        }
    }
}