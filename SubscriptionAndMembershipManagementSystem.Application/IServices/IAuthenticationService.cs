using SubscriptionAndMembershipManagementSystem.Application.DTOs.Auth;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public interface IAuthenticationService
    {
        Task<JwtResponse> GetJWTToken(User user);
        JwtSecurityToken ReadJWTToken(string accessToken);
        Task<(string, DateTime?)> ValidateDetails(JwtSecurityToken jwtToken, string accessToken, string refreshToken);
        Task<JwtResponse> RetrieveRefreshToken(User user, JwtSecurityToken jwtToken, string refreshToken, DateTime? expiryDate = null);

        Task<Response<JwtResponse>> GetRefreshToken(RefreshTokenDTO dto);
        Task<bool> ValidateToken(string accessToken);
        Task<Response<bool>> ConfirmEmailAsync(ConfirmEmailDTO dto);
        Task<Response<JwtResponse>> Login(LoginDTO dto);
    }
}
