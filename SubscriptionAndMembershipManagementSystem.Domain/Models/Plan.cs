using SubscriptionAndMembershipManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.Models
{
    public class Plan
    {
       public Guid Id { get; set; }
       public string Name { get; set; }
       public string Description { get; set; }
       public decimal Price { get; set; }
       public Duration_By_Day Duration { get; set; }
       public ICollection<Subscription> Subscriptions { get; set; }
    }
}
