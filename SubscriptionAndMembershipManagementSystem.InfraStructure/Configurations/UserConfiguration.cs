using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Models;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasMany(u => u.Subscriptions)
              .WithOne(s => s.user)
              .HasForeignKey(s => s.userId)
              .IsRequired();
        }
    }
}
