using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.DTOs.Subsciptions
{
    public class CreateSubscriptionDto
    {
        public string UserId { get; set; }
        public Guid PlanId { get; set; }
    }
}
