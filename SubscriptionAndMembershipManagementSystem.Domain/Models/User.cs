
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;


namespace SubscriptionAndMembershipManagementSystem.Domain.Models
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }
        public virtual ICollection<UserRefreshToken> UserRefreshTokens { get; set; } = new HashSet<UserRefreshToken>();

    }
}
