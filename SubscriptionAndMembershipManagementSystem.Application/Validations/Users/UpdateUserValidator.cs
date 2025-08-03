using FluentValidation;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubscriptionAndMembershipManagementSystem.Application.Validations.Users
{
      public class UpdateUserValidator : AbstractValidator<UpdateUserDTO>
    {
        public UpdateUserValidator() {
            RuleFor(x => x.FirstName)
                  .NotEmpty()
                  .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(100);
            RuleFor(x => x.UserName)
                .NotEmpty();

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(@"^\+?\d{10,15}$");
        }
    }
}
