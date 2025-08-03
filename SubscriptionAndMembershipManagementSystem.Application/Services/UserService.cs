using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Users;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Application.IServices;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _UserRepository;
        private readonly IAuthenticationService _authenticationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlHelper _urlHelper;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly ResponseHandler _responseHandler;

        public UserService(
            IUserRepository UserRepository,
            IAuthenticationService authenticationService,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor,
            IUrlHelper urlHelper,
            IMapper mapper,
            ResponseHandler responseHandler)
        {
            _UserRepository = UserRepository;
            _authenticationService = authenticationService;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _urlHelper = urlHelper;
            _mapper = mapper;
            _responseHandler = responseHandler;
        }





        public async Task<Response<UserDTO?>> AddUser(CreateUserDto dto)
        {
            try
            {
                if (dto is null)
                    return _responseHandler.BadRequest<UserDTO?>("Dto is Null");
                await _UserRepository.BeginTransactionAsync();
                //Check If Email is Exists
                var existUser = await _UserRepository.GetByEmailAsync(dto.Email);
                if (existUser != null) return _responseHandler.Failed<UserDTO?>("Email Already Exists");

                //Check If Username Exists
                var UserByUserName = await _UserRepository.GetByUsernameAsync(dto.UserName);
                if (UserByUserName != null) return _responseHandler.Failed<UserDTO?>("Application UserName Already Exists ");

                //Create User
                var user = _mapper.Map<User>(dto);
                var result = await _UserRepository.CreateUserAsync(user, dto.Password);
                //Failed to Create User
                if (!result.Succeeded)
                    return _responseHandler.Failed<UserDTO?>(string.Join(",", result.Errors.Select(x => x.Description).ToList()));

                await _UserRepository.AddToRoleAsync(user, "USER");

                //Send Confirm Email
                var code = await _UserRepository.GenerateEmailConfirmationTokenAsync(user);
                var resquestAccessor = _httpContextAccessor.HttpContext.Request;
                var returnUrl = resquestAccessor.Scheme + "://" + resquestAccessor.Host + _urlHelper.Action("ConfirmEmail", "Authentication", new { email = user.Email, code = code });
                await _emailService.SendConfirmationEmailAsync(user.Email, returnUrl);

                await _UserRepository.CommitTransactionAsync();

                return _responseHandler.Success<UserDTO?>(_mapper.Map<UserDTO?>(user), "Success");

            }
            catch (Exception ex)
            {
                _UserRepository.RollbackTransactionAsync();
                return _responseHandler.Failed<UserDTO?>("Failed To Add User");
            }
        }

        public async Task<Response<UserDTO?>> GetUserByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return _responseHandler.BadRequest<UserDTO?>("User ID cannot be empty");

            var User = await _UserRepository.GetByIdAsync(id, false);
            if (User == null)
            {
                return _responseHandler.Failed<UserDTO?>($"User not found with ID: {id}");
            }
            var user = _mapper.Map<UserDTO>(User);
            return _responseHandler.Success<UserDTO?>(user, "User Retrieved SuccessFully");
        }

        public async Task<Response<UserDTO?>> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return _responseHandler.BadRequest<UserDTO?>("User Email cannot be empty");
            var User = await _UserRepository.GetByEmailAsync(email);
            if (User == null)
            {

                return _responseHandler.Failed<UserDTO?>($"User not found with email: {email}");
            }
            var user = _mapper.Map<UserDTO>(User);
            return _responseHandler.Success<UserDTO?>(user, "User Retrieved SuccessFully");
        }

        public async Task<Response<IEnumerable<UserDTO>>> GetAllUsersAsync()
        {
            var users = await _UserRepository.GetAllUsersAsync();

            if (users == null)
                return _responseHandler.Failed<IEnumerable<UserDTO>>("Can not retrieve Users");
            var usersDTOs = _mapper.Map<IEnumerable<UserDTO>>(users);

            return _responseHandler.Success<IEnumerable<UserDTO>>(usersDTOs);
        }

        public async Task<Response<UserDTO?>> UpdateUserAsync(UpdateUserDTO userdto)
        {
            if (userdto == null)
                return _responseHandler.BadRequest<UserDTO?>("Dto is Null");

            var ExistingUser = await _UserRepository.GetByIdAsync(userdto.Id);
            if (ExistingUser == null)
                return _responseHandler.Failed<UserDTO?>("user not Found");
            _mapper.Map(userdto, ExistingUser);
            var result = await _UserRepository.UpdateUserAsync(ExistingUser);
            if (!result.Succeeded)
            {
                return _responseHandler.Failed<UserDTO?>("Error Happend when update User");
            }
            return _responseHandler.Success<UserDTO?>(_mapper.Map<UserDTO?>(ExistingUser), "User Login SuccessFully");
        }
        public async Task<Response<bool>> DeleteUserAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return _responseHandler.BadRequest<bool>(false, "Id is Null");

            var User = await _UserRepository.GetByIdAsync(id, true);
            if (User == null)
                return _responseHandler.Failed<bool>("user not Found");

            await _UserRepository.DeleteUserAsync(User);
            return _responseHandler.Deleted<bool>(true);
        }

    }
}
