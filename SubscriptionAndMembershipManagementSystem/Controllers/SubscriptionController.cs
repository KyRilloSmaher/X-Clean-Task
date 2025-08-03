using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Subsciptions;
using SubscriptionAndMembershipManagementSystem.Application.IServices;

namespace SubscriptionAndMembershipManagementSystem.Controllers
{
    [Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Subscribe([FromBody] CreateSubscriptionDto dto)
            => Ok(await _subscriptionService.CreateSubscriptionAsync(dto));

        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> Cancel(Guid id)
            => Ok(await _subscriptionService.CancelSubscriptionAsync(id));

        [HttpGet("active/{userId}")]
        public async Task<IActionResult> GetActive(string userId)
            => Ok(await _subscriptionService.GetActiveSubscriptionAsync(userId));

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserSubscriptions(string userId)
            => Ok(await _subscriptionService.GetUserSubscriptionsAsync(userId));

        [HttpGet("check")]
        public async Task<IActionResult> IsSubscribedToPlan(string userId, Guid planId)
            => Ok(await _subscriptionService.IsUserSubscribedToPlanAsync(userId, planId));
    }

}
