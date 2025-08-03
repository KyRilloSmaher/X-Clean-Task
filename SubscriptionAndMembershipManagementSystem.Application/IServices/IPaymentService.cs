using SubscriptionAndMembershipManagementSystem.Application.DTOs.Payments;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public interface IPaymentService
    {
        Task<Response<PaymentDto?>> CreatePaymentAsync(CreatePaymentDto payment);
        Task<Response<PaymentDto?>> GetPaymentByIdAsync(Guid paymentId);
        Task<Response<PaymentDto?>> GetPaymentByOrderIdAsync(Guid orderId);
        Task<Response<PaymentDto?>> UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus newStatus, string? transactionId = null);
        Task<Response<IEnumerable<PaymentDto>>> GetUserPaymentsAsync(string userId);
        Task<Response<decimal>> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<Response<IEnumerable<PaymentDto>>> GetPaymentsByStatusAsync(PaymentStatus status);
        Task<Response<bool>> ValidatePaymentAsync(Guid paymentId);
    }
}
