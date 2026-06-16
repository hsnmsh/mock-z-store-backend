using FluentValidation;

namespace MockZStore.Modules.Identity.Service.Features.ResetPassword
{
    public class ResetPasswordCommandValidator:AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            RuleFor(x => x.Token).NotEmpty().WithMessage("Token is required.");
            RuleFor(x => x.UserId).NotEmpty().WithMessage("User Id is required.");
            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .MaximumLength(100).WithMessage("Password is too long")
                .Matches(@"[A-Z]").WithMessage("Must include at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Must include at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Must include at least one number");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Please confirm your password");

            RuleFor(x => x)
                .Must(x => x.NewPassword == x.ConfirmPassword)
                .WithMessage("Passwords do not match");
        }
    }
}
