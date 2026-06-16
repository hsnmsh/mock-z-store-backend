using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.AddTag
{
    public class AddTagCommandValidator : AbstractValidator<AddTagCommand>
    {
        public AddTagCommandValidator()
        {
            RuleFor(x => x.TagNames)
                .NotEmpty().WithMessage("Tag names cannot be empty.")
                .Must(names => names.All(name => !string.IsNullOrWhiteSpace(name)))
                .WithMessage("Tag names cannot contain empty or whitespace values.");
        }
    }
}
