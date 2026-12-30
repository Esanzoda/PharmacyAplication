using FluentValidation;
using ProductService.Api.Application.DTOs.Request;

namespace ProductService.Api.Application.CQRS.Category.Validators;

public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryRequestValidator()
    {
        RuleFor(request => request)
            .Must(request => request.Name != null ||
                             request.Description != null)
            .WithMessage("At least one field must be provided");

        RuleFor(request => request.Name)
            .MinimumLength(3)
            .WithMessage("Min length 3")
            .MaximumLength(30)
            .WithMessage("Min length 30");

        RuleFor(request => request.Description)
            .MinimumLength(20)
            .WithMessage("Min length 20");
    }
}