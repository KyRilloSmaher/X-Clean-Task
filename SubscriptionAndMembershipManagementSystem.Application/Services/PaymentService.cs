using AutoMapper;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Payments;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ResponseHandler _responseHandler;
        private readonly IMapper _mapper;

        public PaymentService(IPaymentRepository paymentRepository, ResponseHandler responseHandler, IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _responseHandler = responseHandler;
            _mapper = mapper;
        }

        public async Task<Response<decimal>> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var total = await _paymentRepository.GetTotalRevenueAsync(startDate, endDate);
            return _responseHandler.Success(total);
        }

        public async Task<Response<IEnumerable<PaymentDto>>> GetPaymentsByStatusAsync(PaymentStatus status)
        {
            var payments = await _paymentRepository.GetPaymentsByStatusAsync(status);
            var dtoList = _mapper.Map<IEnumerable<PaymentDto>>(payments);
            return _responseHandler.Success(dtoList);
        }

        public async Task<Response<bool>> ValidatePaymentAsync(Guid paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return _responseHandler.NotFound<bool>("Payment not found");

            return _responseHandler.Success(payment.Status == PaymentStatus.Completed);
        }

        public async Task<Response<PaymentDto?>> CreatePaymentAsync(CreatePaymentDto createPaymentDto)
        {
            if (createPaymentDto == null)
                return _responseHandler.BadRequest<PaymentDto?>("Invalid payment input");

            var payment = _mapper.Map<Payment>(createPaymentDto);
            var created = await _paymentRepository.AddAsync(payment);

            if (created == null)
                return _responseHandler.BadRequest<PaymentDto?>("Failed to create payment");

            return _responseHandler.Created(_mapper.Map<PaymentDto>(created), "Payment created successfully");
        }

        public async Task<Response<PaymentDto?>> GetPaymentByIdAsync(Guid paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return _responseHandler.NotFound<PaymentDto?>("Payment not found");

            return _responseHandler.Success(_mapper.Map<PaymentDto?>(payment));
        }

        public async Task<Response<PaymentDto?>> GetPaymentByOrderIdAsync(Guid subscriptionId)
        {
            var payment = await _paymentRepository.GetPaymentsBySubscribtionIdAsync(subscriptionId);
            if (payment == null)
                return _responseHandler.NotFound<PaymentDto?>("Payment not found for subscription");

            return _responseHandler.Success(_mapper.Map<PaymentDto?>(payment));
        }

        public async Task<Response<PaymentDto?>> UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus newStatus, string? transactionId = null)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId,true);
            if (payment == null)
                return _responseHandler.NotFound<PaymentDto?>("Payment not found");

            payment.Status = newStatus;
            if (!string.IsNullOrEmpty(transactionId))
                payment.TransactionId = transactionId;

            var updated = await _paymentRepository.UpdateAsync(payment);
            if (updated is null)
                return _responseHandler.BadRequest<PaymentDto?>("Failed to update payment");

            return _responseHandler.Success(_mapper.Map<PaymentDto?>(payment), "Payment updated");
        }

        public async Task<Response<IEnumerable<PaymentDto>>> GetUserPaymentsAsync(string userId)
        {
            var payments = await _paymentRepository.GetUserPaymentsAsync(userId);
            var dtoList = _mapper.Map<IEnumerable<PaymentDto>>(payments);
            return _responseHandler.Success(dtoList);
        }
    }
}
