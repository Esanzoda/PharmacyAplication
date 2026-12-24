using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Customer.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Customer.Commands;

public record UpdateCustomerEmailCommand(
    long Id,
    UpdateEmailRequest NewEmail) : IRequest<CustomerResponse>;

public class UpdateCustomerEmailCommandHandler(
    IApplicationDbContext dbContext
) : IRequestHandler<UpdateCustomerEmailCommand, CustomerResponse>
{
    public async Task<CustomerResponse> Handle(UpdateCustomerEmailCommand request, CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers
            .FindAsync([request.Id],
                cancellationToken);

        if (customer is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        if (await dbContext.Customers.AnyAsync(
                x => x.Id != customer.Id &&
                     x.Email == request.NewEmail.Email.ToLower(),
                cancellationToken))
        {
            throw new ResourceIsAlreadyExistException("This email already exist");
        }

        customer.Email = request.NewEmail.Email.ToLower();
        await dbContext.SaveChangesAsync(cancellationToken);

        return CustomerMappers.ToCustomerResponse(customer);
    }
}