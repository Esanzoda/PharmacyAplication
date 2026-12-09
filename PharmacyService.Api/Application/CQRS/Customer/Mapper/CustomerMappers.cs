using PharmacyService.Api.Application.DTOs.Request;
using PharmacyService.Api.Application.DTOs.Response;
using PharmacyService.Api.Domain.Entities;
using Role = PharmacyService.Api.Domain.Enums.Role;

namespace PharmacyService.Api.Application.CQRS.Customer.Mapper;

public static class CustomerMappers
{
    public static CustomerEntity ToCustomer(CustomerRequest request)
    {
        return new CustomerEntity
        {
            Name = request.Name,
            Email = request.Email.ToLower(),
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            Role = Role.Customer
        };
    }

    public static void ToCustomer(
        CustomerEntity customer,
        UpdateCustomerRequest request)
    {
        customer.Name = request.Name;
        customer.Email = request.Email.ToLower();
        customer.PhoneNumber = request.PhoneNumber;
    }

    public static CustomerResponse ToCustomerResponse(
        CustomerEntity customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Address = customer.Address,
            PhoneNumber = customer.PhoneNumber
        };
    }

    public static List<CustomerResponse> ToListCustomerResponse(
        List<CustomerEntity> customers)
    {
        return customers
            .Select(ToCustomerResponse)
            .ToList();
    }
}