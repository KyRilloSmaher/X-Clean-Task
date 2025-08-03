using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.Models
{
    public class Subscription
    {
        public Guid Id { get; set; }
        public SubscriptionStatus subscriptionStatus { get; set; }
        public string userId { get; set; }
        public Guid planId { get; set; }
        public Guid subscriptionId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public User user { get; set; }
        public Plan plan { get; set; }
    }
}
