using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Auth;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Application.IServices;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using SubscriptionAndMembershipManagementSystem.Domain.SettingsModels;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.Services
{

    public class AuthenticationService : IAuthenticationService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly ResponseHandler _responsehandler;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlHelper _urlHelper;
       

        public AuthenticationService(JwtSettings jwtSettings, IUserRepository userRepository, IRefreshTokenRepository refreshTokenRepository, IEmailService emailService, IHttpContextAccessor httpContextAccessor, IUrlHelper urlHelper, ResponseHandler responsehandler, IMapper mapper)
        {
            _jwtSettings = jwtSettings;
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _urlHelper = urlHelper;
            _responsehandler = responsehandler;
            _mapper = mapper;
        }
        public async Task<Response<JwtResponse>> Login(LoginDTO dto)
        {
            if (dto is null)
                return _responsehandler.BadRequest<JwtResponse>("Dto is Null");
            var User = await _userRepository.GetByEmailAsync(dto.Email);
            if (User == null)
                return _responsehandler.Failed<JwtResponse>("Email or Passowrd is Wrong");
            var isValidPassword = await _userRepository.CheckPasswordAsync(User, dto.Password);
            if (!isValidPassword)
                return _responsehandler.Failed<JwtResponse>("Email or Passowrd is Wrong");
            if (!User.EmailConfirmed)
                return _responsehandler.Failed<JwtResponse>("Email is Not Confirmed yet");
            var jwt = await this.GetJWTToken(User);
            return _responsehandler.Success<JwtResponse>(jwt, "User Login SuccessFully");
        }

        public async Task<List<Claim>> GetClaims(User user)
        {
            var roles = await _userRepository.GetUserRolesAsync(user);
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(nameof(UserClaimModel.PhoneNumber), user.PhoneNumber),
            };
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            return claims;
        }
        public JwtSecurityToken ReadJWTToken(string accessToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.ReadJwtToken(accessToken);
        }

        public async Task<(string, DateTime?)> ValidateDetails(JwtSecurityToken jwtToken, string accessToken, string refreshToken)
        {
            var userId = jwtToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                throw new SecurityTokenException("Invalid token");

            var storedRefreshToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
            if (storedRefreshToken == null || storedRefreshToken.UserId != userId || storedRefreshToken.ExpiryDate > DateTime.UtcNow)
                throw new SecurityTokenException("Invalid refresh token");

            return (userId, storedRefreshToken.ExpiryDate);
        }

        public async Task<JwtResponse> RetrieveRefreshToken(User user, JwtSecurityToken jwtToken, string refreshToken, DateTime? expiryDate = null)
        {
            // Validate the old refresh token
            var storedRefreshToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
            if (storedRefreshToken == null)
                throw new SecurityTokenException("Invalid refresh token");

            // Mark the old refresh token as used
            await _refreshTokenRepository.MarkTokenAsUsedAsync(refreshToken);

            // Clean up expired tokens
            await _refreshTokenRepository.DeleteExpiredTokensAsync();

            // Generate new tokens
            var newTokens = await GetJWTToken(user);

            // Revoke the old refresh token
            await _refreshTokenRepository.RevokeTokenAsync(refreshToken);

            return newTokens;
        }
        public async Task<JwtResponse> GetJWTToken(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var claims = await GetClaims(user);
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            var jwtToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwtSettings.AccessTokenExpireDate),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_jwtSettings.Secret)),
                    SecurityAlgorithms.HmacSha256Signature)
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            var refreshToken = new RefreshToken
            {
                UserName = user.UserName,
                TokenString = Guid.NewGuid().ToString(),
                ExpireAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDate),
            };

            var userRefreshToken = new UserRefreshToken
            {
                AddedTime = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpireDate),
                IsUsed = false,
                IsRevoked = false,
                JwtId = jwtToken.Id,
                RefreshToken = refreshToken.TokenString,
                Token = accessToken,
                UserId = user.Id
            };

            await _refreshTokenRepository.AddAsync(userRefreshToken);
            var rs = new JwtResponse
            {
                refreshToken = refreshToken,
                AccessToken = accessToken
            };
            return rs;
        }
        public async Task<bool> ValidateToken(string accessToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);

            try
            {
                tokenHandler.ValidateToken(accessToken, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out _);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<Response<JwtResponse>> GetRefreshToken(RefreshTokenDTO request)
        {
            // Step 1: Validate Access Token
            var token = ReadJWTToken(request.AccessToken);
            if (token == null || token.ValidTo < DateTime.UtcNow)
                return _responsehandler.BadRequest<JwtResponse>("Invalid Access Token");

            // Step 2: Validate Refresh Token
            if (string.IsNullOrEmpty(request.RefreshToken))
                return _responsehandler.BadRequest<JwtResponse>("Invalid Refresh Token");

            // Step 3: Extract User ID
            var userId = token.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return _responsehandler.BadRequest<JwtResponse>("Invalid User ID");

            // Step 4: Verify User Exists
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return _responsehandler.BadRequest<JwtResponse>("User Not Found");

            // Step 5: Validate Token Details
            var (validatedUserId, expiryDate) = await ValidateDetails(
                token,
                request.AccessToken,
                request.RefreshToken
            );

            // Step 6: Verify User IDs Match
            if (validatedUserId != userId)
                return _responsehandler.BadRequest<JwtResponse>("User ID Mismatch");

            // Step 7: Generate New Tokens
            var newTokens = await RetrieveRefreshToken(
                user,
                token,
                request.RefreshToken,
                expiryDate
            );

            // Step 8: Return New Tokens
            return _responsehandler.Success(newTokens);
        }


        public async Task<Response<bool>> ConfirmEmailAsync(ConfirmEmailDTO dto)
        {
            var isValidToken = await _userRepository.ConfirmEmailAsync(dto.email, dto.Code);
            if (!isValidToken)
                return _responsehandler.Success<bool>(false, "Email does not Confirmed");

            return _responsehandler.Success<bool>(true, "Email Is Confirmed"); ;
        }
      
    }
}
