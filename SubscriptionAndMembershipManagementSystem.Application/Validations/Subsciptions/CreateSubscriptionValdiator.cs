using FluentValidation;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Subsciptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.Validations.Subsciptions
{
    public class CreateSubscriptionValdiator : AbstractValidator<CreateSubscriptionDto>
    {
        public CreateSubscriptionValdiator() {
        
        
        }
    }
}
