using FluentValidation;
using PharmacyService.Contract.Request;

namespace GatewayService.Api.Validators.Customer;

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