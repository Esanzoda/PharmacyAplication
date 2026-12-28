using FluentValidation;
using ProductService.Api.Application.DTOs.Request;

namespace ProductService.Api.Application.CQRS.Product.Validators;

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x)
            .Must(x =>
                x.Barcode != null ||
                x.CategoryId != null ||
                x.Country != null ||
                x.Description != null ||
                x.Name != null ||
                x.ProductType != null ||
                x.SalePrice != null)
            .WithMessage("At least one field must be provided");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("Category id must be greater than 0");

        RuleFor(x => x.Name)
            .MaximumLength(40)
            .WithMessage("Max length 40")
            .MinimumLength(4)
            .WithMessage("Min length 4");

        RuleFor(x => x.SalePrice)
            .GreaterThan(0)
            .WithMessage("SalePrice must be greater than 0");

        RuleFor(x => x.Barcode)
            .Matches(@"^[0-9]+$")
            .WithMessage("Only numbers are allowed.");
    }
}