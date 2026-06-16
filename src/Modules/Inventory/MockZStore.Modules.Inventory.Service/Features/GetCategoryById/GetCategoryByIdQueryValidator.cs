using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.GetCategoryById
{
    public class GetCategoryByIdQueryValidator:AbstractValidator<GetCategoryByIdQuery>
    {
        public GetCategoryByIdQueryValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("CategoryId is required.");
        }
    }
}
