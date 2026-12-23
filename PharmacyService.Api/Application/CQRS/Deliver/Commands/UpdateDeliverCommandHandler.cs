using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Deliver.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;

namespace PharmacyService.Api.Application.CQRS.Deliver.Commands;

public record UpdateDeliverCommand(
    long Id,
    UpdateDeliverRequest Request) : IRequest<DeliverResponse>;

public class UpdateDeliverHandler(
    IApplicationDbContext dbContext,
    IGeocodingService geocodingService) : IRequestHandler<UpdateDeliverCommand, DeliverResponse>
{
    public async Task<DeliverResponse> Handle(
        UpdateDeliverCommand request,
        CancellationToken cancellationToken)
    {
        var deliver = await dbContext.Delivers
            .FindAsync([request.Id],
                cancellationToken);

        if (deliver is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        if (request.Request.Name != null)
        {
            deliver.Name = request.Request.Name;
        }

        if (request.Request.PhoneNumber != null)
        {
            var exist = await dbContext.Delivers
                .AnyAsync(x => x.Id != request.Id &&
                               x.PhoneNumber == request.Request.PhoneNumber,
                    cancellationToken);

            if (exist)
            {
                throw new BusinessException("This phone number already exists");
            }
        }

        if (request.Request.Address != null)
        {
            await geocodingService.GetCoordinatesAsync(request.Request.Address);
            deliver.Address = request.Request.Address;
        }

        if (request.Request.VehicleNumber != null)
        {
            var exist = await dbContext.Delivers
                .AnyAsync(x => x.Id != request.Id &&
                               x.VehicleNumber == request.Request.VehicleNumber,
                    cancellationToken);

            if (exist)
            {
                throw new BusinessException("This vehicle number already exists");
            }

            deliver.VehicleNumber = request.Request.VehicleNumber;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return DeliverMappers.ToDeliverResponse(deliver);
    }
}