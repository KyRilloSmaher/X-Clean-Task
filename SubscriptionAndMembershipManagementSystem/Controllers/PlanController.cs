using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Plans;
using SubscriptionAndMembershipManagementSystem.Application.IServices;
using SubscriptionAndMembershipManagementSystem.Helpers;

namespace SubscriptionAndMembershipManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanController : ControllerBase
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAllPlans()
        {
            var result = await _planService.GetAllAsync();
            return GeneralResponse.FinalResponse(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetPlanById(Guid id)
        {
            var result = await _planService.GetByIdAsync(id);
            return GeneralResponse.FinalResponse(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreatePlan([FromBody] CreatePlanDTO dto)
        {
            var result = await _planService.CreateAsync(dto);
            return GeneralResponse.FinalResponse(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] UpdatePlanDto dto)
        {
            var result = await _planService.UpdateAsync(dto);
            return GeneralResponse.FinalResponse(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePlan(Guid id)
        {
            var result = await _planService.DeleteAsync(id);
            return GeneralResponse.FinalResponse(result);
        }
    }
}
