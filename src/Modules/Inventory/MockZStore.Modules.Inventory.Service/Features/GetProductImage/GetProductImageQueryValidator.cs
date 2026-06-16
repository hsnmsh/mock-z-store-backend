using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.GetProductImage
{
    public class GetProductImageQueryValidator : AbstractValidator<GetProductImageQuery>
    {
        public GetProductImageQueryValidator()
        {
            RuleFor(x => x.ImagePath)
                .NotEmpty().WithMessage("ImagePath is required.");
        }
    }
}
