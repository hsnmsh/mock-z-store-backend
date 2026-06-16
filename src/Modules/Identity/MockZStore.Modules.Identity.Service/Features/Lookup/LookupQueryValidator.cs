using FluentValidation;

namespace MockZStore.Modules.Identity.Service.Features.Lookup
{
    public class LookupQueryValidator : AbstractValidator<LookupQuery>
    {
        public LookupQueryValidator()
        {
            RuleFor(x => x.LookupType)
                .NotEmpty().WithMessage("LookupType is required.");
        }
    }
}
