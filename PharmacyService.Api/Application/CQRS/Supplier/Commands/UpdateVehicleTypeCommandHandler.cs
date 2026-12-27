using MediatR;
using PharmacyService.Api.Application.CQRS.Supplier.Mappers;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.CQRS.Supplier.Commands;

public record UpdateVehicleTypeCommand(
    long Id,
    VehicleType NewVehicleType) : IRequest<SupplierResponse>;

public class UpdateVehicleTypeCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<UpdateVehicleTypeCommand, SupplierResponse>
{
    public async Task<SupplierResponse> Handle(UpdateVehicleTypeCommand request, CancellationToken cancellationToken)
    {
        var supplier = await dbContext.Suppliers
            .FindAsync([request.Id],
                cancellationToken);

        if (supplier is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        if (supplier.VehicleType == request.NewVehicleType)
        {
            throw new BusinessException("New vehicle type should be different from the initial one");
        }

        supplier.VehicleType = request.NewVehicleType;

        await dbContext.SaveChangesAsync(cancellationToken);

        return SupplierMappers.ToSupplierResponse(supplier);
    }
}