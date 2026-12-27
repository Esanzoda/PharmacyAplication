using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Supplier.Mappers;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Supplier.Commands;

public record UpdateEmailCommand(
    long Id,
    UpdateEmailRequest UpdateEmailRequest) : IRequest<SupplierResponse>;

public class UpdateEmailCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<UpdateEmailCommand, SupplierResponse>
{
    public async Task<SupplierResponse> Handle(UpdateEmailCommand request, CancellationToken cancellationToken)
    {
        var supplier = await dbContext.Suppliers
            .FindAsync([request.Id],
                cancellationToken);

        if (supplier is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        var existSupplier = await dbContext.Suppliers
            .AnyAsync(x => x.Id != request.Id &&
                           x.Email == request.UpdateEmailRequest.Email.ToLower(),
                cancellationToken);

        if (existSupplier)
        {
            throw new ResourceIsAlreadyExistException("This email already exist");
        }

        supplier.Email = request.UpdateEmailRequest.Email;

        await dbContext.SaveChangesAsync(cancellationToken);
        return SupplierMappers.ToSupplierResponse(supplier);
    }
}