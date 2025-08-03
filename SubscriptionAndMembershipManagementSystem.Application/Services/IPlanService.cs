using AutoMapper;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Plans;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Application.IServices;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.Services
{
    public class PlanService : IPlanService
    {
        private readonly ResponseHandler _responseHandler;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;

        public PlanService(ResponseHandler responseHandler, IMapper mapper, IPlanRepository planRepository)
        {
            _responseHandler = responseHandler;
            _mapper = mapper;
            _planRepository = planRepository;
        }

        public async Task<Response<PlanDto?>> CreateAsync(CreatePlanDTO createPlanDto)
        {
            if (createPlanDto is null)
                return _responseHandler.BadRequest<PlanDto?>("Invalid input");

            var plan = _mapper.Map<Plan>(createPlanDto);
            var createdPlan = await _planRepository.AddAsync(plan);

            if (createdPlan is null)
                return _responseHandler.BadRequest<PlanDto?>("Could not create plan");

            return _responseHandler.Created(_mapper.Map<PlanDto>(createdPlan), "Plan created successfully");
        }

        public async Task<Response<bool>> DeleteAsync(Guid id)
        {
            var exists = await _planRepository.GetByIdAsync(id,true);
            if (exists is null)
                return _responseHandler.NotFound<bool>("Plan not found");

            await _planRepository.DeleteAsync(exists);
            return _responseHandler.Deleted<bool>(true, "Plan deleted successfully");
        }

        public async Task<Response<IEnumerable<PlanDto>>> GetAllAsync()
        {
            var plans = await _planRepository.GetAllAsync();
            var dtoList = _mapper.Map<IEnumerable<PlanDto>>(plans);
            return _responseHandler.Success(dtoList);
        }

        public async Task<Response<PlanDto?>> GetByIdAsync(Guid id)
        {
            var plan = await _planRepository.GetByIdAsync(id);
            if (plan is null)
                return _responseHandler.NotFound<PlanDto?>("Plan not found");

            return _responseHandler.Success<PlanDto?>(_mapper.Map<PlanDto>(plan));
        }

        public async Task<Response<IEnumerable<PlanDto>>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            var plans = await _planRepository.GetPlansByPriceRangeAsync(minPrice, maxPrice);
            var dtoList = _mapper.Map<IEnumerable<PlanDto>>(plans);
            return _responseHandler.Success(dtoList);
        }

        public async Task<Response<bool>> PlanExistsAsync(Guid id)
        {
            var exists = await _planRepository.PlanExistsAsync(id);
            return _responseHandler.Success(exists);
        }

        public async Task<Response<bool>> UpdateAsync(UpdatePlanDto updatePlanDto)
        {
            var existingPlan = await _planRepository.GetByIdAsync(updatePlanDto.Id);
            if (existingPlan is null)
                return _responseHandler.NotFound<bool>("Plan not found");

            _mapper.Map(updatePlanDto, existingPlan);
            var success = await _planRepository.UpdateAsync(existingPlan);

            return success is not null
                ? _responseHandler.Success(true, "Plan updated successfully")
                : _responseHandler.BadRequest<bool>("Update failed");
        }
    }
}
