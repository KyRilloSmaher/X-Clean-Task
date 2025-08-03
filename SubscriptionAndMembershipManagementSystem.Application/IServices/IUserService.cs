using SubscriptionAndMembershipManagementSystem.Application.DTOs.Users;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.IServices
{
    public interface IUserService
    {
        Task<Response<UserDTO?>> AddUser(CreateUserDto dto);
        Task<Response<UserDTO?>> GetUserByIdAsync(string id);
        Task<Response<UserDTO?>> GetUserByEmailAsync(string email);
        Task<Response<IEnumerable<UserDTO>>> GetAllUsersAsync();
        Task<Response<UserDTO?>> UpdateUserAsync(UpdateUserDTO userdto);
        Task<Response<bool>> DeleteUserAsync(string id);
    }
}
