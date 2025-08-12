using backend.DTO;
using backend.Models;
using FluentValidation;
using System.Collections.Generic;
using System.ComponentModel;

namespace backend.DTO
{
    public class UserRegistrationValidator : AbstractValidator<UserRegistrationDto>
    {
        public UserRegistrationValidator() {
            RuleFor(x => x.UserName)
               .NotEmpty().WithMessage("Username is required.")
               .MinimumLength(4).WithMessage("Username must be at least 4 characters.")
               .MaximumLength(30).WithMessage("Username cannot exceed 30 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.")
                .MaximumLength(30).WithMessage("Password cannot exceed 30 characters.")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches(@"\d").WithMessage("Password must contain at least one number.")
                .Matches(@"[!@#$%^&*(),.?\:{ }|<>]").WithMessage("Password must contain at least one special character.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage("Role ID must be a positive number.");

        }
    }
}
