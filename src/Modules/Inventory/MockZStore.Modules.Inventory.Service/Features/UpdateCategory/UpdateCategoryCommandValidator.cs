using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateCategory
{
    public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator() 
        { 
            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("CategoryId is required");

            RuleFor(x => x.CategoryName)
                .NotEmpty()
                .WithMessage("CategoryName is required");

        }
    }
}
