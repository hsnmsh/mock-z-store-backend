using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.GetTagById
{
    public class GetTagByIdQueryValidator : AbstractValidator<GetTagByIdQuery>
    {
        public GetTagByIdQueryValidator()
        {
            RuleFor(x => x.TagId)
                .NotEmpty()
                .WithMessage("TagId is required.");
        }
    }
}
