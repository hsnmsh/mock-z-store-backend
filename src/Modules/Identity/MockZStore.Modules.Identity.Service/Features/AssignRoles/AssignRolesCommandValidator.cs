using FluentValidation;

namespace MockZStore.Modules.Identity.Service.Features.AssignRoles
{
    public class AssignRolesCommandValidator : AbstractValidator<AssignRolesCommand>
    {
        public AssignRolesCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");

            RuleFor(x => x.Roles)
                .NotEmpty().WithMessage("At least one role must be assigned.")
                .Must(roles => roles.All(role => !string.IsNullOrWhiteSpace(role)))
                .WithMessage("Roles cannot contain empty or whitespace values.");
        }
    }
}
