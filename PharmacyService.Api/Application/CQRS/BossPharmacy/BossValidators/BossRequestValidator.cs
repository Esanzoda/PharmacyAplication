using FluentValidation;
using PharmacyService.Api.Application.DTOs.Request;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.BossValidators;

public class BossRequestValidator : AbstractValidator<BossPharmacyRequest>
{
    public BossRequestValidator()
    {
        RuleFor(x => x.PharmacyId)
            .GreaterThan(0)
            .WithMessage("Id should not be greater then 0");
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name should not be empty");

        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("Address should not be empty");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number should not be empty");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password should not be empty");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email should not be empty")
            .EmailAddress()
            .WithMessage("Invalid email format");
    }
}