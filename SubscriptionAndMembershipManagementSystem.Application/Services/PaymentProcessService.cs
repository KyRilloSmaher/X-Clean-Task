using SubscriptionAndMembershipManagementSystem.Application.DTOs.Payments;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public class PaymentProcessService :  IPaymentProcessService
    {

        private static readonly Dictionary<Guid, PaymentDto> _payments = new();

        public Task<PaymentResultDto> ProcessPaymentAsync(CreatePaymentDto dto)
        {
            return Task.FromResult(new PaymentResultDto { 
             Message ="",
             PaymentId = Guid.NewGuid(),
             Success = true,
             ProcessedAt = DateTime.UtcNow,
            });
        }

        public Task<PaymentDto> GetPaymentByIdAsync(Guid id)
        {
            _payments.TryGetValue(id, out var payment);
            return Task.FromResult(payment);
        }
    }
}
