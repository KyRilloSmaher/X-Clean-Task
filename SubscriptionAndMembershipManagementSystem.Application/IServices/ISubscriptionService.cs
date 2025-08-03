using SubscriptionAndMembershipManagementSystem.Application.DTOs;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Subsciptions;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public interface ISubscriptionService
    {
        Task<Response<IEnumerable<SubscriptionDto>>> GetUserSubscriptionsAsync(string userId);
        Task<Response<SubscriptionDto?>> GetActiveSubscriptionAsync(string userId);
        Task<Response<SubscriptionDto>> CreateSubscriptionAsync(CreateSubscriptionDto dto);
        Task<Response<bool>> CancelSubscriptionAsync(Guid subscriptionId);
        Task<Response<bool>> IsUserSubscribedToPlanAsync(string userId, Guid planId);
    }
}
