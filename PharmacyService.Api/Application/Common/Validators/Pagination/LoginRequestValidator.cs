using FluentValidation;
using PharmacyService.Api.Application.DTOs.Request;

namespace PharmacyService.Api.Application.Common.Validators.Pagination;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .MinimumLength(8)
            .WithMessage("Minimum Length 8 ");
    }
}