using SubscriptionAndMembershipManagementSystem.Application.DTOs.Payments;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public interface IPaymentProcessService
    {
        public Task<PaymentResultDto> ProcessPaymentAsync(CreatePaymentDto dto);
        Task<PaymentDto> GetPaymentByIdAsync(Guid id);
    }
}
