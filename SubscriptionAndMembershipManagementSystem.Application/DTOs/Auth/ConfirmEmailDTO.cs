using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.DTOs.Auth
{
    public class ConfirmEmailDTO
    {
            public string email { get; set; }
            public string Code { get; set; }
    }
}
