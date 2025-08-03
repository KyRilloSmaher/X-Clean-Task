using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SubscriptionAndMembershipManagementSystem.Domain.Models;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using SubscriptionAndMembershipManagementSystem.InfraStructure.Context;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure.Repositories
{
    public class UserRepository :GenericRepository<User>, IUserRepository
    {
        #region Feild(s)
        private readonly UserManager<User> _UserManager;
        private readonly ApplicationDBContext _context;
        #endregion

        #region Constructor(s)
        public UserRepository(UserManager<User> UserManager, ApplicationDBContext context) : base(context)
        {
            _UserManager = UserManager ?? throw new ArgumentNullException(nameof(UserManager));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        #endregion

        #region Method(s)
        public async Task BeginTransactionAsync()
        {
            await _context.Database.BeginTransactionAsync();
        }
        public async Task CommitTransactionAsync()
        {
            await _context.Database.CommitTransactionAsync();
        }

        public async Task RollbackTransactionAsync()
        {
            await _context.Database.RollbackTransactionAsync();
        }

        public async Task<User?> GetByIdAsync(string UserId, bool trackChanges = false)
        {
            return trackChanges
                ? await _UserManager.Users.SingleOrDefaultAsync(u => u.Id == UserId)
                : await _UserManager.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == UserId);
        }

        public async Task<User?> GetByEmailAsync(string email, bool trackChanges = false)
        {
            return trackChanges
                ? await _UserManager.Users.SingleOrDefaultAsync(u => u.Email == email)
                : await _UserManager.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email);
        }
        public async Task<User?> GetByUsernameAsync(string Username, bool trackChanges = false)
        {
            return trackChanges
                ? await _UserManager.Users.SingleOrDefaultAsync(u => u.UserName == Username)
                : await _UserManager.Users.AsNoTracking().SingleOrDefaultAsync(u => u.UserName == Username);
        }
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _UserManager.GetUsersInRoleAsync("User");
        }
        public async Task<IEnumerable<User>> GetAllAdminsAsync()
        {
            return await _UserManager.GetUsersInRoleAsync("Admin");
        }

        // Basic User Operations

        public async Task<IdentityResult> CreateUserAsync(User User, string password)
        {
            var result = await _UserManager.CreateAsync(User, password);
            return result;
        }

        public async Task<IdentityResult> UpdateUserAsync(User User)
        {
            var result = await _UserManager.UpdateAsync(User);
            return result;
        }

        public async Task<IdentityResult> DeleteUserAsync(User User)
        {
            var result = await _UserManager.DeleteAsync(User);
            return result;
        }

        public async Task<bool> IsEmailUniqueAsync(string email)
        {
            var User = await _UserManager.FindByEmailAsync(email);
            return User == null;
        }

        public async Task<bool> IsUsernameUniqueAsync(string Username)
        {
            var User = await _UserManager.FindByNameAsync(Username);
            return User == null;
        }

        public async Task<bool> CheckPasswordAsync(User User, string password)
        {
            return await _UserManager.CheckPasswordAsync(User, password);
        }

        public async Task<bool> ChangePasswordAsync(User User, string currentPassword, string newPassword)
        {
            var result = await _UserManager.ChangePasswordAsync(User, currentPassword, newPassword);
            return result.Succeeded;
        }

        public async Task<string> GeneratePasswordResetTokenAsync(User User)
        {
            return await _UserManager.GeneratePasswordResetTokenAsync(User);
        }

        public async Task<bool> ResetPasswordAsync(User User, string token, string newPassword)
        {
            var result = await _UserManager.ResetPasswordAsync(User, token, newPassword);
            return result.Succeeded;
        }

        public async Task<IList<string>> GetUserRolesAsync(User User)
        {
            return await _UserManager.GetRolesAsync(User);
        }

        public async Task<bool> AddToRoleAsync(User User, string role)
        {
            var result = await _UserManager.AddToRoleAsync(User, role);
            return result.Succeeded;
        }

        public async Task<bool> RemoveFromRoleAsync(User User, string role)
        {
            var result = await _UserManager.RemoveFromRoleAsync(User, role);
            return result.Succeeded;
        }

        public async Task<bool> IsInRoleAsync(User User, string role)
        {
            return await _UserManager.IsInRoleAsync(User, role);
        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(User User)
        {
            return await _UserManager.GenerateEmailConfirmationTokenAsync(User);
        }

        public async Task<bool> ConfirmEmailAsync(string email, string token)
        {
            var User = await GetByEmailAsync(email, true);

            if (User != null)
            {
                // _context.Entry(User).State = EntityState.Detached;

                var result = await _UserManager.ConfirmEmailAsync(User, token);
                if (result.Succeeded)
                {
                    User.EmailConfirmed = true;
                    await _UserManager.UpdateAsync(User);
                }
                return result.Succeeded;
            }
            return false;
        }

        public async Task<bool> IsEmailConfirmedAsync(User User)
        {
            return await _UserManager.IsEmailConfirmedAsync(User);
        }

        public async Task<bool> SetLockoutEnabledAsync(User User, bool enabled)
        {
            var result = await _UserManager.SetLockoutEnabledAsync(User, enabled);
            return result.Succeeded;
        }

        public async Task<bool> IsLockedOutAsync(User User)
        {
            return await _UserManager.IsLockedOutAsync(User);
        }

        public async Task<DateTimeOffset?> GetLockoutEndDateAsync(User User)
        {
            return await _UserManager.GetLockoutEndDateAsync(User);
        }

        public async Task<bool> SetLockoutEndDateAsync(User User, DateTimeOffset? lockoutEnd)
        {
            var result = await _UserManager.SetLockoutEndDateAsync(User, lockoutEnd);
            return result.Succeeded;
        }

        public async Task<int> GetAccessFailedCountAsync(User User)
        {
            return await _UserManager.GetAccessFailedCountAsync(User);
        }

        public async Task<bool> ResetAccessFailedCountAsync(User User)
        {
            var result = await _UserManager.ResetAccessFailedCountAsync(User);
            return result.Succeeded;
        }

        // Additional custom methods not directly available in UserManager
        public async Task<IEnumerable<User>> GetUsersByRoleAsync(string role)
        {
            return await _UserManager.GetUsersInRoleAsync(role);
        }

        public async Task<IEnumerable<User>> SearchUsersAsync(string searchTerm)
        {
            return await _UserManager.Users
                .Where(u =>
                    u.Email.Contains(searchTerm) ||
                    u.UserName.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task RemovePasswordAsync(User User)
        {
            await _UserManager.RemovePasswordAsync(User);
        }

        public async Task<bool> HasPasswordAsync(User User)
        {
            return await _UserManager.HasPasswordAsync(User);
        }

        public Task<IdentityResult> AddPasswordAsync(User User, string password)
        {
            var result = _UserManager.AddPasswordAsync(User, password);
            return result;
        }
        #endregion
    }
}
