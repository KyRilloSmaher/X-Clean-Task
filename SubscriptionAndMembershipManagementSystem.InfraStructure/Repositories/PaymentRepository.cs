using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using SubscriptionAndMembershipManagementSystem.InfraStructure.Context;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Repositories
{
    public class PaymentRepository:GenericRepository<Payment>,IPaymentRepository
    {
        #region  Feild(s)
        protected readonly ApplicationDBContext _dbContext;
        #endregion

        #region Constructor(s)

        public PaymentRepository(ApplicationDBContext dBContext):base(dBContext)
        {
            _dbContext = dBContext;
        }
        #endregion

        #region Handle Methods 


        public async Task<decimal> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _dbContext.Payments
                .Where(p => p.Status == PaymentStatus.Completed);

            if (startDate.HasValue)
                query = query.Where(p => p.CreatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(p => p.CreatedAt <= endDate.Value);

            return await query.SumAsync(p => p.Amount);
        }
        public async Task<Payment?> GetPaymentsBySubscribtionIdAsync(Guid subscriptionId)
        {
            return await _dbContext.Payments.AsNoTracking()
                .FirstOrDefaultAsync(p => p.SubscriptionId == subscriptionId);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status)
        {
            return await _dbContext.Payments
                .Where(p => p.Status == status)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IEnumerable<Payment>> GetUserPaymentsAsync(string userId)
        {
            return await _dbContext.Payments
                .Include(p => p.subscription)
                .Where(p => p.subscription.userId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }


        public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbContext.Payments
                .Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdatePaymentStatusAsync(int paymentId, PaymentStatus newStatus)
        {
            var payment = await _dbContext.Payments.FindAsync(paymentId);
            if (payment == null) return false;

            payment.Status = newStatus;
            _dbContext.Payments.Update(payment);
            return await _dbContext.SaveChangesAsync() > 0;
        }
        #endregion
    }
}
