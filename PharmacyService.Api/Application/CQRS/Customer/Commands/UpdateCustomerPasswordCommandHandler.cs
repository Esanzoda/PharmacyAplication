using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.Password;

namespace PharmacyService.Api.Application.CQRS.Customer.Commands;

public record UpdateCustomerPasswordCommand(
    long Id,
    UpdatePasswordRequest UpdatePasswordRequest) : IRequest<string>;

public class UpdateCustomerPasswordHandler(
    IDistributedCache cache,
    IApplicationDbContext dbContext,
    IPasswordService passwordService) : IRequestHandler<UpdateCustomerPasswordCommand, string>
{
    public async Task<string> Handle(
        UpdateCustomerPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers
            .FindAsync([request.Id],
                cancellationToken);

        if (customer is null)
        {
            throw new ResourceNotFoundException("Customer not found");
        }

        var passwordCheck =
            await passwordService.PasswordVerify(request.UpdatePasswordRequest.OldPassword, customer.PasswordHash);

        if (!passwordCheck)
        {
            throw new BusinessException("Invalid password");
        }

        customer.PasswordHash = await passwordService.PasswordHash(request.UpdatePasswordRequest.NewPassword);
        await dbContext.SaveChangesAsync(cancellationToken);

        var key = $"CustomerById-{customer.Id}";
        await cache.RemoveAsync(key, cancellationToken);

        var response = $"Your password update successfully {request.UpdatePasswordRequest.NewPassword}";

        return response;
    }
}