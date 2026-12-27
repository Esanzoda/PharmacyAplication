using MediatR;
using Microsoft.EntityFrameworkCore;
using PharmacyService.Api.Application.CQRS.Employee.Mapper;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Application.Exception;

namespace PharmacyService.Api.Application.CQRS.Employee.Commands;

public record UpdateEmployeeSalaryCommand(
    long PharmacyId,
    long EmployeeId,
    decimal NewSalary) : IRequest<EmployeeResponse>;

public class UpdateEmployeeSalaryCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<UpdateEmployeeSalaryCommand, EmployeeResponse>
{
    public async Task<EmployeeResponse> Handle(UpdateEmployeeSalaryCommand request, CancellationToken cancellationToken)
        {
        var employee = await dbContext.Employees
            .FirstOrDefaultAsync(x => x.PharmacyId == request.PharmacyId &&
                                      x.Id == request.EmployeeId,
                cancellationToken);

        if (employee is null)
        {
            throw new ResourceNotFoundException("Not Fount");
        }

        employee.Salary = request.NewSalary;

        await dbContext.SaveChangesAsync(cancellationToken);

        return EmployeeMappers.ToEmployeeResponse(employee);
    }
}