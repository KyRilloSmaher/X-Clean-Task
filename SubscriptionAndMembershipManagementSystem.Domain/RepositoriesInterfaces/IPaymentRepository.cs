using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces
{
    public interface IPaymentRepository:IGenericRepository<Payment>
    {

        Task<Payment?> GetPaymentsBySubscribtionIdAsync(Guid subscritbtionId);
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status);
        Task<IEnumerable<Payment>> GetUserPaymentsAsync(string userId);
        Task<bool> UpdatePaymentStatusAsync(int paymentId, PaymentStatus newStatus);
        Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null);

    }
}
