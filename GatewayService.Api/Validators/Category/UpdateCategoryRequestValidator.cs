using FluentValidation;
using ProductService.Contract.Request;

namespace GatewayService.Api.Validators.Category;

public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryRequestValidator()
    {
        RuleFor(request => request)
            .Must(x =>
                x.Name != null ||
                x.Description != null)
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