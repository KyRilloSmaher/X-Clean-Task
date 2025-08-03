using System;

namespace SubscriptionAndMembershipManagementSystem.Application.DTOs.Payments
{
    public class PaymentResultDto
    {
        public Guid PaymentId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public string? TransactionId { get; set; }
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
} 