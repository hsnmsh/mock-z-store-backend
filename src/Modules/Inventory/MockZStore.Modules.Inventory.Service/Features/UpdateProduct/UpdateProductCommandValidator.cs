using FluentValidation;

namespace MockZStore.Modules.Inventory.Service.Features.UpdateProduct
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Product Id is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Product name is required.");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than zero.");
            RuleFor(x => x.AvailableQuantity).GreaterThanOrEqualTo(0).WithMessage("Available quantity cannot be negative.");
            RuleFor(x => x.Images).Must(images => images == null || images.All(image => !string.IsNullOrEmpty(image.FileName) && !string.IsNullOrEmpty(image.ContentType)))
               .WithMessage("Each image must have a valid file name, content type, and content.");

            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Category ID is required.");
            RuleFor(x => x.TagIds).Must(tags => tags == null || tags.All(tag => !string.IsNullOrEmpty(tag))).WithMessage("Each tag ID must be a non-empty string.");


        }
    }
}
