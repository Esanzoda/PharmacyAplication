using FluentValidation;
using PharmacyService.Contract.Request;

namespace GatewayService.Api.Validators.BossValidators;

public class UpdateBossRequestValidator : AbstractValidator<UpdateBossPharmacyRequest>
{
    public UpdateBossRequestValidator()
    {
        RuleFor(x => x)
            .Must(x =>
                x.Name != null ||
                x.Address != null ||
                x.PhoneNumber != null ||
                x.Email != null)
            .WithMessage("At least one field must be provided");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^[0-9]+$")
            .WithMessage("Only numbers are allowed.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Invalid email format");
    }
}