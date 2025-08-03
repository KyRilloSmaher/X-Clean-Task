using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Payments;
using SubscriptionAndMembershipManagementSystem.Application.IServices;
using SubscriptionAndMembershipManagementSystem.Helpers;
using static System.Runtime.InteropServices.JavaScript.JSType;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Domain.Enums;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "User")]
public class CheckoutController : ControllerBase
{
    private readonly IPaymentProcessService _paymentService;
    private readonly IServer _server;

    public CheckoutController(IPaymentProcessService paymentService, IServer server)
    {
        _paymentService = paymentService;
        _server = server;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> CheckoutOrder([FromBody] CreatePaymentDto dto)
    {
        var result = await _paymentService.ProcessPaymentAsync(dto);
        var address = _server.Features.Get<IServerAddressesFeature>()?.Addresses.FirstOrDefault() ?? "http://localhost:5000";
        var redirectUrl = result.Success
            ? $"{address}/api/checkout/success?paymentId={result.PaymentId}"
            : $"{address}/api/checkout/failed";

        return GeneralResponse.FinalResponse(new Response<PaymentResultDto>
        {
            StatusCode = System.Net.HttpStatusCode.OK,
            Data = result,
        });
    }

    [HttpGet("success")]
    public async Task<IActionResult> CheckoutSuccess([FromQuery] Guid paymentId)
    {
        var payment = await _paymentService.GetPaymentByIdAsync(paymentId);
        if (payment == null) return NotFound("Payment not found");
        return Ok(new { Message = "Checkout successful!", Payment = payment });
    }

    [HttpGet("failed")]
    public IActionResult CheckoutFailed()
    {
        return BadRequest("Checkout failed. Please try again.");
    }
}
