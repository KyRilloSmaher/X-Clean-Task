using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Subsciptions;
using SubscriptionAndMembershipManagementSystem.Application.IServices;
using SubscriptionAndMembershipManagementSystem.Application.Services;
using SubscriptionAndMembershipManagementSystem.Helpers;
using System.Security.Claims;

namespace SubscriptionAndMembershipManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserSubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public UserSubscriptionController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetCurrentUserSubscriptions(string userId) {
            var result = await _subscriptionService.GetActiveSubscriptionAsync(userId);
            return GeneralResponse.FinalResponse(result);
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Subscribe([FromBody] CreateSubscriptionDto dto)
        {
            var result = await _subscriptionService.CreateSubscriptionAsync(dto);
            return GeneralResponse.FinalResponse(result);
        }

        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var result = await _subscriptionService.CancelSubscriptionAsync(id);
            return GeneralResponse.FinalResponse(result);
        }

    }

}
