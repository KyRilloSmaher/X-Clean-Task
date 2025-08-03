using FluentValidation;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Plans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.Validations.Plans
{
    public class UpdatePlanValidator : AbstractValidator<UpdatePlanDto>
    {
        public UpdatePlanValidator() {
        }
    }
}
