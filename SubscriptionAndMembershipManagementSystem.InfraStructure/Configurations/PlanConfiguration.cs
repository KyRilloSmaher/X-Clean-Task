using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Models;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(p => p.Description)
                  .HasMaxLength(500);

            builder.Property(p => p.Price)
                  .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Duration)
                  .IsRequired();
        }
    }
}
