using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PharmacyService.Api.Application.CQRS.Employee.Mapper;
using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Employee.Commands;

public record UpdateEmployeeEmailCommand(
    long PharmacyId,
    UpdateEmailRequest UpdateEmailRequest) : IRequest<EmployeeResponse>;

public class UpdateEmployeeEmailCommandHandler(
    IApplicationDbContext dbContext,
    IDistributedCache cache) : IRequestHandler<UpdateEmployeeEmailCommand, EmployeeResponse>
{
    public async Task<EmployeeResponse> Handle(UpdateEmployeeEmailCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await dbContext.Employees
            .FirstOrDefaultAsync(x => x.PharmacyId == request.PharmacyId &&
                                      x.Id == request.UpdateEmailRequest.Id,
                cancellationToken);

        if (employee is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        var existEmployee = await dbContext.Employees
            .AnyAsync(x => x.PharmacyId == request.PharmacyId &&
                           x.Id != request.UpdateEmailRequest.Id &&
                           x.Email == request.UpdateEmailRequest.Email.ToLower(),
                cancellationToken);

        if (existEmployee)
        {
            throw new ResourceIsAlreadyExistException("This email already exist");
        }

        employee.Email = request.UpdateEmailRequest.Email;

        await dbContext.SaveChangesAsync(cancellationToken);

        var key = $"Employee-{employee.PharmacyId}-{employee.Id}";
        await cache.RemoveAsync(key, cancellationToken);

        return EmployeeMappers.ToEmployeeResponse(employee);
    }
}