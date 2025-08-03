using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces
{
    public interface ISubscriptionRepository:IGenericRepository<Subscription>
    {
        Task<ICollection<Subscription>> GetByUserIdAsync(string userId);
        Task<Subscription?> GetActiveSubscriptionForUserAsync(string userId);
        Task <bool> CancelSubscriptionAsync(Guid id);
        Task<bool> IsUserSubscribedToPlanAsync(string userId, Guid planId);
    }
}
