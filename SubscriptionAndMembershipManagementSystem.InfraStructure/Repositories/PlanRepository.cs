using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using SubscriptionAndMembershipManagementSystem.InfraStructure.Context;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Repositories
{
    public class PlanRepository : GenericRepository<Plan>,IPlanRepository
    {
        #region Fields
        protected readonly ApplicationDBContext _dbContext;
        #endregion

        #region Constructor
        public PlanRepository(ApplicationDBContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
        #endregion

        #region Handle Methods

        public async Task<bool> PlanExistsAsync(Guid id)
        {
            return await _dbContext.Plans.AnyAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Plan>> GetPlansByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _dbContext.Plans
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .ToListAsync();
        }

        #endregion
    }
}

