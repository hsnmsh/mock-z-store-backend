using FluentValidation;

namespace MockZStore.Modules.Identity.Service.Features.CreateEmployee
{
    public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(50).WithMessage("First name is too long");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .MaximumLength(50).WithMessage("Last name is too long");

            RuleFor(x => x.DateOfBirth)
                .NotNull().WithMessage("Date of birth is required")
                .Must(d => d.HasValue && d.Value.Date <= DateTime.Today)
                .WithMessage("Date of birth cannot be in the future");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required");


            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .MinimumLength(8).WithMessage("Phone number is too short")
                .MaximumLength(20).WithMessage("Phone number is too long")
                .Matches(@"^\+?[0-9\s\-()]+$")
                .WithMessage("Invalid phone number");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email address");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .MaximumLength(100).WithMessage("Password is too long")
                .Matches(@"[A-Z]").WithMessage("Must include at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Must include at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Must include at least one number");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Please confirm your password");

            RuleFor(x => x)
                .Must(x => x.Password == x.ConfirmPassword)
                .WithMessage("Passwords do not match");
        }
    }
}
