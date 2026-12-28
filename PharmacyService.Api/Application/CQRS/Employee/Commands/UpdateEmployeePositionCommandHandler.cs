using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Employee.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;
using PharmacyService.Api.Domain.Enums;

namespace PharmacyService.Api.Application.CQRS.Employee.Commands;

public record UpdateEmployeePositionCommand(
    long PharmacyId,
    long EmployeeId,
    Position NewPosition) : IRequest<EmployeeResponse>;

public class UpdateEmployeePositionCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<UpdateEmployeePositionCommand, EmployeeResponse>
{
    public async Task<EmployeeResponse> Handle(UpdateEmployeePositionCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await dbContext.Employees
            .FirstOrDefaultAsync(x => x.PharmacyId == request.PharmacyId &&
                                      x.Id == request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            throw new ResourceNotFoundException("Not found");
        }

        employee.Position = request.NewPosition;

        await dbContext.SaveChangesAsync(cancellationToken);
        
        return EmployeeMappers.ToEmployeeResponse(employee);
    }
}