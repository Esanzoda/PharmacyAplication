using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Entities;
using Role = PharmacyService.Api.Domain.Enums.Role;

namespace PharmacyService.Api.Application.CQRS.Employee.Mapper;

public static class EmployeeMappers
{
    public static EmployeeEntity ToEmployee(EmployeeRequest request)
    {
        return new EmployeeEntity
        {
            Name = request.Name,
            Email = request.Email.ToLower(),
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            Salary = request.Salary,
            Position = request.Position,
            Role = Role.Employee
        };
    }

    public static void ToEmployee(EmployeeEntity employee, UpdateEmployeeRequest request)
    {
        employee.Name = request.Name;
        employee.Email = request.Email.ToLower();
        employee.PhoneNumber = request.PhoneNumber;
        employee.Address = request.Address;
    }

    public static EmployeeResponse ToEmployeeResponse(EmployeeEntity employee)
    {
        return new EmployeeResponse
        {
            Id = employee.Id,
            PharmacyId = employee.PharmacyId,
            Name = employee.Name,
            Address = employee.Address,
            Email = employee.Email,
            PhoneNumber = employee.PhoneNumber,
            Salary = employee.Salary,
            Position = employee.Position
        };
    }

    public static List<EmployeeResponse> ToListEmployeeResponse(List<EmployeeEntity> employees)
    {
        return employees
            .Select(ToEmployeeResponse)
            .ToList();
    }
}