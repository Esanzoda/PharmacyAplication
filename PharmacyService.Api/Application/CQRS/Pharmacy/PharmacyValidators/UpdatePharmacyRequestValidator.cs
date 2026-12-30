using FluentValidation;
using PharmacyService.Api.Application.DTOs.Request;

namespace PharmacyService.Api.Application.CQRS.Pharmacy.PharmacyValidators;

public class UpdatePharmacyRequestValidator : AbstractValidator<UpdatePharmacyRequest>
{
    public UpdatePharmacyRequestValidator()
    {
        RuleFor(x => x)
            .Must(x =>
                x.Name != null ||
                x.Address != null ||
                x.Email != null ||
                x.PhoneNumber != null ||
                x.ClosingTime != null ||
                x.OpeningTime != null)
            .WithMessage("At least one field must be provided");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^[0-9]+$")
            .WithMessage("Only numbers are allowed.");

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Invalid email format");
    }
}