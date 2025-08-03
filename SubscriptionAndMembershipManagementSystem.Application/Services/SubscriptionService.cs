using AutoMapper;
using SubscriptionAndMembershipManagementSystem.Application.DTOs;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Subsciptions;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly ResponseHandler _responsehandler;
        private readonly IMapper _mapper;
        private readonly ISubscriptionRepository _subscriptionRepository;

        public SubscriptionService(ResponseHandler responsehandler, IMapper mapper, ISubscriptionRepository subscriptionRepository)
        {
            _responsehandler = responsehandler;
            _mapper = mapper;
            _subscriptionRepository = subscriptionRepository;
        }

        public async Task<Response<IEnumerable<SubscriptionDto>>> GetUserSubscriptionsAsync(string userId)
        {
            var subscriptions = await _subscriptionRepository.GetByUserIdAsync(userId);

            if (subscriptions == null || !subscriptions.Any())
                return _responsehandler.NotFound<IEnumerable<SubscriptionDto>>("No subscriptions found.");

            var dtoList = _mapper.Map<IEnumerable<SubscriptionDto>>(subscriptions);
            return _responsehandler.Success(dtoList);
        }

        public async Task<Response<SubscriptionDto?>> GetActiveSubscriptionAsync(string userId)
        {
            var subscription = await _subscriptionRepository.GetActiveSubscriptionForUserAsync(userId);

            if (subscription == null)
                return _responsehandler.NotFound<SubscriptionDto?>("No active subscription found.");

            var dto = _mapper.Map<SubscriptionDto>(subscription);
            return _responsehandler.Success<SubscriptionDto?>(dto);
        }

        public async Task<Response<SubscriptionDto>> CreateSubscriptionAsync(CreateSubscriptionDto dto)
        {
            if (dto == null)
                return _responsehandler.BadRequest<SubscriptionDto>("Invalid subscription data.");

            var subscription = _mapper.Map<Subscription>(dto);
            var created = await _subscriptionRepository.Add(subscription);

            if (created == null)
                return _responsehandler.BadRequest<SubscriptionDto>("Subscription could not be created.");

            var resultDto = _mapper.Map<SubscriptionDto>(created);
            return _responsehandler.Created(resultDto, "Subscription created successfully.");
        }

        public async Task<Response<bool>> CancelSubscriptionAsync(Guid subscriptionId)
        {
            var existing = await _subscriptionRepository.GetByIdAsync(subscriptionId);
            if (existing == null)
                return _responsehandler.NotFound<bool>("Subscription not found.");

            existing.subscriptionStatus =SubscriptionStatus.Cancelled;
            var updated = await _subscriptionRepository.UpdateAsync(existing);
            return updated is null
                ? _responsehandler.Success(true, "Subscription cancelled successfully.")
                : _responsehandler.Failed<bool>("Failed to cancel subscription.");
        }

        public async Task<Response<bool>> IsUserSubscribedToPlanAsync(string userId, Guid planId)
        {
            var isSubscribed = await _subscriptionRepository.IsUserSubscribedToPlanAsync(userId, planId);
            return _responsehandler.Success(isSubscribed);
        }
    }
}
