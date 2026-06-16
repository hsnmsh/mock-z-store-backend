using FluentValidation;

namespace MockZStore.Modules.Identity.Service.Features.UpdateEmployee;

public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(50).WithMessage("First name is too long");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(50).WithMessage("Last name is too long");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required")
            .Must(d => d.Date <= DateTime.Today)
            .WithMessage("Date of birth cannot be in the future");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MinimumLength(8).WithMessage("Phone number is too short")
            .MaximumLength(20).WithMessage("Phone number is too long")
            .Matches(@"^\+?[0-9\s\-()]+$")
            .WithMessage("Invalid phone number");


        When(
            x => IsPasswordRequested(x),
            () =>
            {
                RuleFor(x => x.CurrentPassword)
                    .NotEmpty().WithMessage("Current password is required when changing password");

                RuleFor(x => x.NewPassword)
                    .NotEmpty().WithMessage("New password is required when changing password")
                    .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                    .MaximumLength(100).WithMessage("Password is too long")
                    .Matches(@"[A-Z]").WithMessage("Must include at least one uppercase letter")
                    .Matches(@"[a-z]").WithMessage("Must include at least one lowercase letter")
                    .Matches(@"[0-9]").WithMessage("Must include at least one number");

                RuleFor(x => x.ConfirmNewPassword)
                    .NotEmpty().WithMessage("Please confirm your new password");

                RuleFor(x => x)
                    .Must(x => x.NewPassword == x.ConfirmNewPassword)
                    .WithMessage("New passwords do not match");
            });
    }

    private static bool IsPasswordRequested(UpdateEmployeeCommand x)
    {
        var currentPassword = x.CurrentPassword;
        var newPassword = x.NewPassword;
        var confirmNewPassword = x.ConfirmNewPassword;

        var any = !string.IsNullOrWhiteSpace(currentPassword)
            || !string.IsNullOrWhiteSpace(newPassword)
            || !string.IsNullOrWhiteSpace(confirmNewPassword);

        return any;
    }
}
