using FluentValidation;
using PharmacyService.Api.Application.DTOs.Request;

namespace PharmacyService.Api.Application.CQRS.Employee.EmployeeValidators;

public class UpdateEmployeeEmailRequestValidator : AbstractValidator<UpdateEmailRequest>
{
    public UpdateEmployeeEmailRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id should greater then 0");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email shouldn't be empty")
            .EmailAddress()
            .WithMessage("Invalid email format");
    }
}