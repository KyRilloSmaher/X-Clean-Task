
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Plans;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public interface IPlanService
    {
        Task<Response<IEnumerable<PlanDto>>> GetAllAsync();
        Task<Response<PlanDto?>> GetByIdAsync(Guid id);
        Task<Response<IEnumerable<PlanDto>>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<Response<PlanDto?>> CreateAsync(CreatePlanDTO createPlanDto);
        Task<Response<bool>> UpdateAsync(UpdatePlanDto updatePlanDto);
        Task<Response<bool>> DeleteAsync(Guid id);
        Task<Response<bool>> PlanExistsAsync(Guid id);
    }
}
