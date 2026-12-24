using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PharmacyService.Api.Application.CQRS.Customer.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;

namespace PharmacyService.Api.Application.CQRS.Customer.Commands;

public record UpdateCustomerCommand(
    long Id,
    UpdateCustomerRequest Request) : IRequest<CustomerResponse>;

public class UpdateCustomerCommandHandler(
    IDistributedCache cache,
    IApplicationDbContext dbContext,
    IGeocodingService geocodingService) : IRequestHandler<UpdateCustomerCommand, CustomerResponse>
{
    public async Task<CustomerResponse> Handle(
        UpdateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers
            .FindAsync([request.Id],
                cancellationToken);

        if (customer == null)
        {
            throw new ResourceNotFoundException($"Customer not found with id {request.Id}");
        }

        if (request.Request.Name != null)
        {
            customer.Name = request.Request.Name;
        }

        if (request.Request.PhoneNumber != null)
        {
            var phoneNumberExist = await dbContext.Customers
                .AnyAsync(
                    x => x.Id != request.Id &&
                         x.PhoneNumber == request.Request.PhoneNumber,
                    cancellationToken);
            if (phoneNumberExist)
            {
                throw new ResourceIsAlreadyExistException(
                    $"Customer already exists with this phone number {request.Request.PhoneNumber}");
            }

            customer.PhoneNumber = request.Request.PhoneNumber;
        }

        if (request.Request.Address != null)
        {
            var geocoding = await geocodingService.GetCoordinatesAsync(request.Request.Address);
            customer.Address = request.Request.Address;
            customer.Latitude = geocoding.Lat;
            customer.Longitude = geocoding.Lng;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var key = $"CustomerById-{customer.Id}";
        await cache.RemoveAsync(key, cancellationToken);

        return CustomerMappers.ToCustomerResponse(customer);
    }
}