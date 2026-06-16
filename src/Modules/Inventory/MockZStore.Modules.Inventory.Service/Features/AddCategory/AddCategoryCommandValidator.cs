using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.AddCategory
{
    public class AddCategoryCommandValidator : AbstractValidator<AddCategoryCommand>
    {
        public AddCategoryCommandValidator()
        {
            RuleFor(x => x.CategoryNames)
                .NotEmpty().WithMessage("Category names cannot be empty.")
                .Must(names => names.All(name => !string.IsNullOrWhiteSpace(name)))
                .WithMessage("Category names cannot contain empty or whitespace values.");
        }
    }
}
