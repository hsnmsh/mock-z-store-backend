using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.Lookup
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
