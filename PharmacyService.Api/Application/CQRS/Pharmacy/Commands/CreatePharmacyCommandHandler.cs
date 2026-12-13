using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Pharmacy.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;

namespace PharmacyService.Api.Application.CQRS.Pharmacy.Commands;

public record CreatePharmacyCommand(
    PharmacyRequest Request) : IRequest<PharmacyResponse>;

public class CreatePharmacyCommandHandler(
    IApplicationDbContext dbContext,
    IGeocodingService geocodingService) : IRequestHandler<CreatePharmacyCommand, PharmacyResponse>
{
    public async Task<PharmacyResponse> Handle(
        CreatePharmacyCommand request,
        CancellationToken cancellationToken)
    {
        var pharmacyExists = await dbContext.Pharmacies
            .AnyAsync(x => x.Email == request.Request.Email ||
                           x.PhoneNumber == request.Request.PhoneNumber ||
                           (
                               x.Name == request.Request.Name &&
                               x.Address == request.Request.Address
                           )
                , cancellationToken);

        if (pharmacyExists)
        {
            throw new ResourceIsAlreadyExistException("Pharmacy with this information already exist");
        }

        var newPharmacy = PharmacyMappers.ToPharmacy(request.Request);
        var geoCoding = await geocodingService.GetCoordinatesAsync(newPharmacy.Address);

        if (geoCoding == null)
        {
            throw new BusinessException("Cannot found coordinates for this address");
        }

        newPharmacy.Latitude = geoCoding.Lat;
        newPharmacy.Longitude = geoCoding.Lng;

        await dbContext.Pharmacies
            .AddAsync(newPharmacy, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return PharmacyMappers.ToPharmacyResponse(newPharmacy);
    }
}