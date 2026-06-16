using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.DeleteTag
{
    public class DeleteTagCommandValidator : AbstractValidator<DeleteTagCommand>
    {
        public DeleteTagCommandValidator()
        {
            RuleFor(x => x.TagId).NotEmpty().WithMessage("TagId is required.");
        }
    }
}
