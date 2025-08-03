using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.DTOs.Users
{
    public class UserDTO
    {
        public string Id { set; get; }
        public string UserName { get; set; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

    }
}
