using FluentValidation;

namespace MockZStore.Modules.Identity.Service.Features.SwitchEmployee
{
    public class SwitchEmployeeCommandValidator : AbstractValidator<SwitchEmployeeCommand>
    {
        public SwitchEmployeeCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");
        }
    }
}
