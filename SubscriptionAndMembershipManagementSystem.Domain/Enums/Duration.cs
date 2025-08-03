using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Domain.Enums
{
    public enum Duration_By_Day
    {
        [EnumMember(Value = "30 Days")]
        ThirtyDays = 30,

        [EnumMember(Value = "60 Days")]
        SixtyDays = 60,

        [EnumMember(Value = "90 Days")]
        NinetyDays = 90,

        [EnumMember(Value = "180 Days")]
        SixMonths = 180,

        [EnumMember(Value = "365 Days")]
        OneYear = 365
    }
}
