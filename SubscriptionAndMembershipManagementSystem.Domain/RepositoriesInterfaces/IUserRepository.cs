
using Microsoft.AspNetCore.Identity;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces
{
    public interface IUserRepository
    {
        // Transaction Management
        Task BeginTransactionAsync();

        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();

        // Basic User Operations
        Task<User?> GetByIdAsync(string UserId, bool trackChanges = false);
        Task<User?> GetByEmailAsync(string email, bool trackChanges = false);
        Task<User?> GetByUsernameAsync(string Username, bool trackChanges = false);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<IEnumerable<User>> GetAllAdminsAsync();
        Task<IdentityResult> CreateUserAsync(User User, string password);
        Task<IdentityResult> UpdateUserAsync(User User);
        Task<IdentityResult> DeleteUserAsync(User User);

        // User Verification
        Task<bool> IsEmailUniqueAsync(string email);
        Task<bool> IsUsernameUniqueAsync(string Username);

        // Password Management
        Task<bool> CheckPasswordAsync(User User, string password);
        Task<bool> ChangePasswordAsync(User User, string currentPassword, string newPassword);
        Task<string> GeneratePasswordResetTokenAsync(User User);
        Task<bool> ResetPasswordAsync(User User, string token, string newPassword);
        Task RemovePasswordAsync(User User);
        Task<bool> HasPasswordAsync(User User);
        Task<IdentityResult> AddPasswordAsync(User User, string password);
        // Role Management
        Task<IList<string>> GetUserRolesAsync(User User);
        Task<bool> AddToRoleAsync(User User, string role);
        Task<bool> RemoveFromRoleAsync(User User, string role);
        Task<bool> IsInRoleAsync(User User, string role);

        // Email Confirmation
        Task<string> GenerateEmailConfirmationTokenAsync(User User);
        Task<bool> ConfirmEmailAsync(string email, string token);
        Task<bool> IsEmailConfirmedAsync(User User);

        // Lockout/Account Status
        Task<bool> SetLockoutEnabledAsync(User User, bool enabled);
        Task<bool> IsLockedOutAsync(User User);
        Task<DateTimeOffset?> GetLockoutEndDateAsync(User User);
        Task<bool> SetLockoutEndDateAsync(User User, DateTimeOffset? lockoutEnd);
        Task<int> GetAccessFailedCountAsync(User User);
        Task<bool> ResetAccessFailedCountAsync(User User);
    }
}
