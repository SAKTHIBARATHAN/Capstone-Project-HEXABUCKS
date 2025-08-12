using backend.Models;
using FluentValidation;

namespace backend.Models
{
    public class EmployeeValidator : AbstractValidator<Employee>
    {
        public EmployeeValidator()
        {
            RuleFor(e => e.FirstName)
           .NotEmpty().WithMessage("First name is required")
           .Length(5, 30).WithMessage("First name must be 5 to 30 characters");

            RuleFor(e => e.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .Length(5, 30).WithMessage("Last name must be be 5 to 30 characters");

            RuleFor(e => e.DOB)
                .NotEmpty().WithMessage("Date of Birth is required")
                .LessThan(DateTime.Today).WithMessage("DOB must be in the past");

            RuleFor(e => e.Gender)
                .NotEmpty().WithMessage("Gender is required")
                .Must(g => g == "Male" || g == "Female" || g == "Other")
                .WithMessage("Gender must be Male, Female, or Other");

            RuleFor(e => e.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(e => e.Phone)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\d{10}$").WithMessage("Phone number must be 10 digits");

            RuleFor(e => e.Address)
                .NotEmpty().WithMessage("Address is required")
                .MaximumLength(200).WithMessage("Address can't exceed 200 characters");

            RuleFor(e => e.DateOfJoining)
                .NotEmpty().WithMessage("Date of Joining is required")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Date of Joining cannot be in the future");
        }

    }
}
