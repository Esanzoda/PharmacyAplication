using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Pharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;

namespace PharmacyService.Api.Application.CQRS.Pharmacy.Commands;

public record UpdatePharmacyCommand(
    long Id,
    UpdatePharmacyRequest UpdatePharmacyRequest) : IRequest<PharmacyResponse>;

public class UpdatePharmacyCommandHandler(
    IApplicationDbContext dbContext,
    IGeocodingService geocodingService)
    : IRequestHandler<UpdatePharmacyCommand, PharmacyResponse>
{
    public async Task<PharmacyResponse> Handle(UpdatePharmacyCommand request, CancellationToken cancellationToken)
    {
        var pharmacy = await dbContext.Pharmacies
            .FindAsync([request.Id],
                cancellationToken);
        
        if (pharmacy is null)
        {
            throw new ResourceNotFoundException("Pharmacy not found");
        }

        if (request.UpdatePharmacyRequest.Name != null)
        {
            pharmacy.Name = request.UpdatePharmacyRequest.Name;
        }

        if (request.UpdatePharmacyRequest.Address != null)
        {
            var location = await geocodingService.GetCoordinatesAsync(request.UpdatePharmacyRequest.Address);
            pharmacy.Address = request.UpdatePharmacyRequest.Address;
            pharmacy.Latitude = location.Lat;
            pharmacy.Longitude = location.Lng;
        }

        if (request.UpdatePharmacyRequest.Email != null)
        {
            if (await dbContext.Pharmacies
                    .AnyAsync(x => x.Id != pharmacy.Id &&
                                   x.Email == request.UpdatePharmacyRequest.Email.ToLower(),
                        cancellationToken))
            {
                throw new ResourceIsAlreadyExistException("Email already exist");
            }

            pharmacy.Email = request.UpdatePharmacyRequest.Email.ToLower();
        }

        if (request.UpdatePharmacyRequest.PhoneNumber != null)
        {
            if (await dbContext.Pharmacies
                    .AnyAsync(x => x.Id != pharmacy.Id &&
                                   x.PhoneNumber == request.UpdatePharmacyRequest.PhoneNumber,
                        cancellationToken))
            {
                throw new ResourceIsAlreadyExistException("Phone number already exist");
            }
        }

        if (request.UpdatePharmacyRequest.OpeningTime != null)
        {
            pharmacy.OpeningTime = (TimeOnly)request.UpdatePharmacyRequest.OpeningTime!;
        }

        if (request.UpdatePharmacyRequest.ClosingTime != null)
        {
            pharmacy.ClosingTime = (TimeOnly)request.UpdatePharmacyRequest.ClosingTime!;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return PharmacyMappers.ToPharmacyResponse(pharmacy);
    }
}