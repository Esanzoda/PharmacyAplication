using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Supplier.Mappers;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;

namespace PharmacyService.Api.Application.CQRS.Supplier.Commands;

public record UpdateSupplierCommand(
    long Id,
    UpdateSupplierRequest UpdateSupplierRequest) : IRequest<SupplierResponse>;

public class UpdateSupplierCommandHandler(
    IApplicationDbContext dbContext,
    IGeocodingService geocodingService) : IRequestHandler<UpdateSupplierCommand, SupplierResponse>
{
    public async Task<SupplierResponse> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await dbContext.Suppliers
            .FirstOrDefaultAsync(x => x.Id == request.Id,
                cancellationToken);

        if (supplier == null)
        {
            throw new ResourceNotFoundException("Suppler not found");
        }

        if (request.UpdateSupplierRequest.Name != null)
        {
            supplier.Name = request.UpdateSupplierRequest.Name;
        }

        if (request.UpdateSupplierRequest.Address != null)
        {
            await geocodingService.GetCoordinatesAsync(request.UpdateSupplierRequest.Address);
            supplier.Address = request.UpdateSupplierRequest.Address;
        }

        if (request.UpdateSupplierRequest.PhoneNumber != null)
        {
            var existNumber = await dbContext.Suppliers
                .AnyAsync(x => x.Id != request.Id &&
                               x.PhoneNumber == request.UpdateSupplierRequest.PhoneNumber,
                    cancellationToken);

            if (existNumber)
            {
                throw new ResourceIsAlreadyExistException("Supplier already exist with this number");
            }

            supplier.PhoneNumber = request.UpdateSupplierRequest.PhoneNumber;
        }

        if (request.UpdateSupplierRequest.VehicleNumber != null)
        {
            var existVehicleNumber = await dbContext.Suppliers
                .AnyAsync(x => x.Id != request.Id &&
                               x.VehicleNumber == request.UpdateSupplierRequest.VehicleNumber.ToUpper(),
                    cancellationToken);

            if (existVehicleNumber)
            {
                throw new ResourceIsAlreadyExistException("Supplier already exist with this vehicle number");
            }

            supplier.VehicleNumber = request.UpdateSupplierRequest.VehicleNumber;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return SupplierMappers.ToSupplierResponse(supplier);
    }
}