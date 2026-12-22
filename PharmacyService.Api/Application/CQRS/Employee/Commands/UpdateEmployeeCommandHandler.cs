using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PharmacyService.Api.Application.CQRS.Employee.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Services.GoogleMaps;

namespace PharmacyService.Api.Application.CQRS.Employee.Commands;

public record UpdateEmployeeCommand(
    long PharmacyId,
    long EmployeeId,
    UpdateEmployeeRequest Request) : IRequest<EmployeeResponse>;

public class UpdateEmployeeHandler(
    IApplicationDbContext dbContext,
    IDistributedCache cache,
    IGeocodingService geocodingService) : IRequestHandler<UpdateEmployeeCommand, EmployeeResponse>
{
    public async Task<EmployeeResponse> Handle(
        UpdateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        var newName = request.Request.Name;
        var newPhoneNumber = request.Request.PhoneNumber;
        var newAddress = request.Request.Address;

        if (newName is null && newAddress is null && newPhoneNumber is null)
        {
            throw new BusinessException("Nothing changed");
        }

        var employee = await dbContext.Employees
            .FirstOrDefaultAsync(x => x.PharmacyId == request.PharmacyId &&
                                      x.Id == request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            throw new ResourceNotFoundException($"Employee with id {request.EmployeeId} not found");
        }

        if (newName != null)
        {
            employee.Name = newName;
        }

        if (newAddress != null)
        {
            await geocodingService.GetCoordinatesAsync(newAddress);
            employee.Address = newAddress;
        }

        if (newPhoneNumber != null)
        {
            var employeeExist = await dbContext.Employees
                .AnyAsync(x => x.PharmacyId == request.PharmacyId &&
                               x.Id != request.EmployeeId &&
                               x.PhoneNumber == newPhoneNumber
                    , cancellationToken);

            if (employeeExist)
            {
                throw new ResourceIsAlreadyExistException(
                    $"Number {request.Request.PhoneNumber} already exists");
            }

            employee.PhoneNumber = newPhoneNumber;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var key = $"Employee-{employee.PharmacyId}-{employee.Id}";
        await cache.RemoveAsync(key, cancellationToken);

        return EmployeeMappers.ToEmployeeResponse(employee);
    }
}