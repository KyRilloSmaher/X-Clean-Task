using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using SubscriptionAndMembershipManagementSystem.InfraStructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Repositories
{
    public class SubscriptionRepository : GenericRepository<Subscription>,ISubscriptionRepository
    {
        #region Field(s)
        protected readonly ApplicationDBContext _dbContext;
        #endregion

        #region Constructor(s)
        public SubscriptionRepository(ApplicationDBContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
        #endregion

        #region Handle Methods

        public async Task<ICollection<Subscription>> GetByUserIdAsync(string userId)
        {
            return await _dbContext.Subscriptions
                .Include(s => s.plan)
                .Where(s => s.userId == userId)
                .ToListAsync();
        }

        public async Task<Subscription?> GetActiveSubscriptionForUserAsync(string userId)
        {
            return await _dbContext.Subscriptions
                .Include(s => s.plan)
                .Where(s => s.userId == userId &&
                            s.subscriptionStatus == SubscriptionStatus.Active &&
                            s.EndDate >= DateTime.UtcNow)
                .OrderByDescending(s => s.StartDate)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CancelSubscriptionAsync(Guid id)
        {
            var subscription = await _dbContext.Subscriptions.FindAsync(id);

            if (subscription == null)
                return false;

            subscription.subscriptionStatus = SubscriptionStatus.Cancelled;
            subscription.EndDate = DateTime.UtcNow;

            _dbContext.Subscriptions.Update(subscription);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsUserSubscribedToPlanAsync(string userId, Guid planId)
        {
            return await _dbContext.Subscriptions
                .AnyAsync(s => s.userId == userId &&
                               s.planId == planId &&
                               s.subscriptionStatus == SubscriptionStatus.Active &&
                               s.EndDate >= DateTime.UtcNow);
        }

        public async Task<IEnumerable<Subscription>> GetExpiringSubscriptionsAsync(int daysAhead = 7)
        {
            var expiryDate = DateTime.UtcNow.AddDays(daysAhead);
            return await _dbContext.Subscriptions
                .Include(s => s.user)
                .Include(s => s.plan)
                .Where(s => s.subscriptionStatus == SubscriptionStatus.Active &&
                           s.EndDate <= expiryDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Subscription>> GetExpiredSubscriptionsAsync()
        {
            return await _dbContext.Subscriptions
                .Include(s => s.user)
                .Include(s => s.plan)
                .Where(s => s.subscriptionStatus == SubscriptionStatus.Active &&
                           s.EndDate < DateTime.UtcNow)
                .ToListAsync();
        }


        public async Task<IEnumerable<Subscription>> GetSubscriptionsForRenewalAsync()
        {
            return await _dbContext.Subscriptions
                .Include(s => s.user)
                .Include(s => s.plan)
                .Where(s => s.subscriptionStatus == SubscriptionStatus.Active &&
                           s.EndDate <= DateTime.UtcNow.AddDays(1))
                .ToListAsync();
        }

        #endregion
    }
}
