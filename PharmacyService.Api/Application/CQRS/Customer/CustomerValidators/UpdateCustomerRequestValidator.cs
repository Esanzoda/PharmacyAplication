using FluentValidation;
using PharmacyService.Api.Application.DTOs.Request;

namespace PharmacyService.Api.Application.CQRS.Customer.CustomerValidators;

public class UpdateCustomerRequestValidator : AbstractValidator<UpdateCustomerRequest>
{
    public UpdateCustomerRequestValidator()
    {
        RuleFor(x => x)
            .Must(x =>
                x.Name != null ||
                x.Address != null ||
                x.PhoneNumber != null)
            .WithMessage("At least one field must be provided");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^[0-9]+$")
            .WithMessage("Only numbers are allowed.");
    }
}