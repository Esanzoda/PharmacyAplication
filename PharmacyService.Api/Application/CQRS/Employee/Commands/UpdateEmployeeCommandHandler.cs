using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PharmacyService.Api.Application.CQRS.Employee.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Employee.Commands;

public record UpdateEmployeeCommand(
    long PharmacyId,
    long EmployeeId,
    UpdateEmployeeRequest Request) : IRequest<EmployeeResponse>;

public class UpdateEmployeeHandler(
    IApplicationDbContext dbContext,
    IDistributedCache cache) : IRequestHandler<UpdateEmployeeCommand, EmployeeResponse>
{
    public async Task<EmployeeResponse> Handle(
        UpdateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await dbContext.Employees
            .FirstOrDefaultAsync(x => x.PharmacyId == request.PharmacyId &&
                                      x.Id == request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            throw new ResourceNotFoundException($"Employee with id {request.EmployeeId} not found");
        }

        var employeeExist = await dbContext.Employees
            .AnyAsync(x => x.PharmacyId == request.PharmacyId &&
                           x.Id != request.EmployeeId &&
                           (
                               x.Email == request.Request.Email.ToLower() ||
                               x.PhoneNumber == request.Request.PhoneNumber
                           ), cancellationToken);

        if (employeeExist)
        {
            throw new ResourceIsAlreadyExistException(
                $"Email: {request.Request.Email} or Number{request.Request.PhoneNumber} already exists");
        }

        EmployeeMappers.ToEmployee(employee, request.Request);
        await dbContext.SaveChangesAsync(cancellationToken);

        var key = $"Employee-{request.PharmacyId}-{employee.Id}";
        await cache.RemoveAsync(key, cancellationToken);
        
        return EmployeeMappers.ToEmployeeResponse(employee);
    }
}