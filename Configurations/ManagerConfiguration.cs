using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankManagementSystem.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    void IEntityTypeConfiguration<Manager>.Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.HasKey(m => m.Id);


        builder.HasOne(m => m.branch)
            .WithOne(b => b.manager)
            .HasForeignKey<Manager>(m => m.BranchId);
    }
}