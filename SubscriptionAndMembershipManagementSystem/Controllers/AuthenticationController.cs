using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Auth;
using SubscriptionAndMembershipManagementSystem.Application.IServices;

namespace SubscriptionAndMembershipManagementSystem.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IUserService _userService;

        public AuthenticationController(IAuthenticationService authenticationService, IUserService userService)
        {
            _authenticationService = authenticationService;
            _userService = userService;
        }

        /// <summary>
        /// Confirms a user's email address.
        /// </summary>
        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailDTO dto)
        {
            var response = await _authenticationService.ConfirmEmailAsync(dto);
            if (response.Succeeded)
            {
                return Content("<h1>Email Confirmed Successfully!</h1>", "text/html");
            }
            return Content("<h1>Invalid or Expired Confirmation Link!</h1>", "text/html");
        }

        /// <summary>
        /// Logs in a user and returns JWT + refresh token.
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var response = await _authenticationService.Login(dto);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Issues a new access token using a refresh token.
        /// </summary>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDTO dto)
        {
            var response = await _authenticationService.GetRefreshToken(dto);
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
