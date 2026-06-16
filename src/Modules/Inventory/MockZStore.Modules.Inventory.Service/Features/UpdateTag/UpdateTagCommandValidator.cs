using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateTag
{
    public class UpdateTagCommandValidator : AbstractValidator<UpdateTagCommand>
    {
        public UpdateTagCommandValidator()
        {
            RuleFor(x => x.TagId)
                .NotEmpty()
                .WithMessage("TagId is required");

            RuleFor(x => x.TagName)
                .NotEmpty()
                .WithMessage("TagName is required");
        }
    }
}
