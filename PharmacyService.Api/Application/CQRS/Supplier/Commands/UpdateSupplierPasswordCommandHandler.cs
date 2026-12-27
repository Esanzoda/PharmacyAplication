using MediatR;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.Password;

namespace PharmacyService.Api.Application.CQRS.Supplier.Commands;

public record UpdateSupplierPasswordCommand(
    long Id,
    UpdatePasswordRequest UpdatePasswordRequest) : IRequest<string>;

public class UpdateSupplierPasswordCommandHandler(
    IApplicationDbContext dbContext,
    IPasswordService passwordService) : IRequestHandler<UpdateSupplierPasswordCommand, string>
{
    public async Task<string> Handle(
        UpdateSupplierPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var supplier = await dbContext.Suppliers
            .FindAsync([request.Id],
                cancellationToken);

        if (supplier is null)
        {
            throw new ResourceNotFoundException("Supplier not found");
        }

        var passwordCheck =
            await passwordService.PasswordVerify(request.UpdatePasswordRequest.OldPassword, supplier.PasswordHash);
        if (!passwordCheck)
        {
            throw new BusinessException("Invalid password");
        }

        supplier.PasswordHash = await passwordService.PasswordHash(request.UpdatePasswordRequest.NewPassword);

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = $"Your password update successfully {request.UpdatePasswordRequest.NewPassword}";

        return response;
    }
}