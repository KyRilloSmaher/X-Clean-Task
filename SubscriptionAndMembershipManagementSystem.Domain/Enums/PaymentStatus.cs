using System.Runtime.Serialization;

namespace SubscriptionAndMembershipManagementSystem.Domain.Enums
{

    public enum PaymentStatus
    {
        [EnumMember(Value = "Pending")]
        Pending,

        [EnumMember(Value = "Completed")]
        Completed,

        [EnumMember(Value = "Failed")]
        Failed,

        [EnumMember(Value = "Refunded")]
        Refunded,

        [EnumMember(Value = "Cancelled")]
        Cancelled
    }

}
