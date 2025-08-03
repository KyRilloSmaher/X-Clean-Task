using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using System;

namespace SubscriptionAndMembershipManagementSystem.Domain.Models
{
        public class Payment
        {
            public Guid Id { get; set; }
            public Guid SubscriptionId { get; set; }
            public decimal Amount { get; set; }
            public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
            public string? TransactionId { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public Subscription subscription { get; set; }
        }
    
}
