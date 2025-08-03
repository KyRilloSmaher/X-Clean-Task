using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Models;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            builder.Property(p => p.Status)
                  .IsRequired();

            builder.Property(p => p.CreatedAt)
                  .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(p => p.subscription)
                  .WithMany()
                  .HasForeignKey(p => p.SubscriptionId)
                  .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
