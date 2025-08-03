using SubscriptionAndMembershipManagementSystem.Application.DTOs.Plans;
using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.DTOs.Subsciptions
{
    public class SubscriptionDto
    {
        public Guid Id { get; set; }
        public SubscriptionStatus SubscriptionStatus { get; set; }
        public string UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public PlanDto Plan { get; set; }
    }
}
