using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces
{
    public interface IPlanRepository:IGenericRepository<Plan>
    {
        Task<bool> PlanExistsAsync(Guid id);
        Task<IEnumerable<Plan>> GetPlansByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    }
}
