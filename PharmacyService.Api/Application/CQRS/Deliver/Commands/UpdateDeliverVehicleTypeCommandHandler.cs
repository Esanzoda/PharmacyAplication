using MediatR;
using PharmacyService.Api.Application.CQRS.Deliver.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.CQRS.Deliver.Commands;

public record UpdateDeliverVehicleTypeCommand(
    long Id,
    VehicleType NewVehicleType) : IRequest<DeliverResponse>;

public class UpdateDeliverVehicleTypeCommandHandler(
    IApplicationDbContext dbContext
) : IRequestHandler<UpdateDeliverVehicleTypeCommand, DeliverResponse>
{
    public async Task<DeliverResponse> Handle(UpdateDeliverVehicleTypeCommand request,
        CancellationToken cancellationToken)
    {
        var deliver = await dbContext.Delivers
            .FindAsync([request.Id],
                cancellationToken);

        if (deliver is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        if (deliver.VehicleType == request.NewVehicleType)
        {
            throw new BusinessException("New vehicle type should be different from the initial one");
        }

        deliver.VehicleType = request.NewVehicleType;

        await dbContext.SaveChangesAsync(cancellationToken);

        return DeliverMappers.ToDeliverResponse(deliver);
    }
}