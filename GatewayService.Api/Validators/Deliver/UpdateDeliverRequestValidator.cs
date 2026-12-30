using FluentValidation;
using PharmacyService.Contract.Request;

namespace GatewayService.Api.Validators.Deliver;

public class UpdateDeliverRequestValidator : AbstractValidator<UpdateDeliverRequest>
{
    public UpdateDeliverRequestValidator()
    {
        RuleFor(x => x)
            .Must(x =>
                x.Name != null ||
                x.Address != null ||
                x.PhoneNumber != null ||
                x.VehicleNumber != null)
            .WithMessage("At least one field must be provided");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^[0-9]+$")
            .WithMessage("Only numbers are allowed.");
    }
}