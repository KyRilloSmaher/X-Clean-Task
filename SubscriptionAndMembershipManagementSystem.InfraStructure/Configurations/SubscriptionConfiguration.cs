using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Models;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.subscriptionStatus)
                  .IsRequired();

            builder.Property(s => s.StartDate)
                  .IsRequired();

            builder.Property(s => s.EndDate)
                  .IsRequired();

            builder.HasOne(s => s.plan)
                  .WithMany(p => p.Subscriptions)
                  .HasForeignKey(s => s.subscriptionId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.user)
                  .WithMany(u => u.Subscriptions)
                  .HasForeignKey(s => s.userId)
                  .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
