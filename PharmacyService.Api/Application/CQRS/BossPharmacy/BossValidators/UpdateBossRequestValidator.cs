using FluentValidation;
using PharmacyService.Api.Application.DTOs.Request;

namespace PharmacyService.Api.Application.CQRS.BossPharmacy.BossValidators;

public class UpdateBossRequestValidator : AbstractValidator<UpdateBossPharmacyRequest>
{
    public UpdateBossRequestValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Invalid email format");
    }
}