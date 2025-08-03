using FluentValidation;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.Validations.Auth
{
    public class ConfirmEmailDTOValidator : AbstractValidator<ConfirmEmailDTO>

    {
        public ConfirmEmailDTOValidator()
        {
            RuleFor(x => x.email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress();

            RuleFor(x => x.Code)
          .NotEmpty().WithMessage("code is required.")
          .MinimumLength(6).WithMessage("code must be at least 6 characters.");
        }
    }
}
