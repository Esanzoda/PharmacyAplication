using FluentValidation;
using PharmacyService.Api.Application.DTOs.Request;

namespace PharmacyService.Api.Application.Common.Validators;

public class UpdatePasswordRequestValidator : AbstractValidator<UpdatePasswordRequest>
{
    public UpdatePasswordRequestValidator()
    {
        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .WithMessage("NewPassword is required")
            .MinimumLength(8)
            .WithMessage("NewPassword must be at least 8 characters");

        RuleFor(x => x.OldPassword)
            .NotEmpty()
            .WithMessage("OldPassword is required")
            .MinimumLength(8)
            .WithMessage("OldPassword must be at least 8 characters");
    }
}