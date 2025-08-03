using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.Enums
{
    public enum SubscriptionStatus
    {
        [EnumMember(Value = "Active")]
        Active,
        [EnumMember(Value = "Expired")]
        Expired,
        [EnumMember(Value = "Cancelled")]
        Cancelled
    }
}
