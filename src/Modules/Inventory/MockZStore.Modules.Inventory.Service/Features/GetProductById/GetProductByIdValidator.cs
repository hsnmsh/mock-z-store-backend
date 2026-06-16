using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.GetProductById
{
    public class GetProductByIdValidator:AbstractValidator<GetProductByIdQuery>
    {
        public GetProductByIdValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("ProductId is required.");
        }
    }
}
