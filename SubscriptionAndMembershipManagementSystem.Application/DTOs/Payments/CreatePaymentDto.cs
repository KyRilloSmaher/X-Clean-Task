using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.DTOs.Payments
{
    public class CreatePaymentDto
    {
        public Guid SubscriptionId { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Currency { get; set; } = "USD";
    }
}
