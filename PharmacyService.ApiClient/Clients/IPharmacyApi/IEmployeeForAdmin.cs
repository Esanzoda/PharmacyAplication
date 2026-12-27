using PharmacyService.Contract.Enums;
using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;
using Refit;

namespace PharmacyService.ApiClient.Clients.IPharmacyApi;

public interface IEmployeeForAdmin
{
    [Post("/api/EmployeeControllerForAdmin/Add")]
    Task<EmployeeResponse> Add(
        [Body] EmployeeRequest request,
        long pharmacyId);

    [Patch("/api/EmployeeControllerForAdmin/UpdateSalary")]
    Task<EmployeeResponse> UpdateSalary(long pharmacyId, long employeeId,
        decimal newSalary);

    [Patch("/api/EmployeeControllerForAdmin/UpdatePosition")]
    Task<EmployeeResponse> UpdatePosition(long pharmacyId, long employeeId,
        Position newPosition);

    [Get("/api/EmployeeControllerForAdmin/GetById")]
    Task<EmployeeResponse> GetById(
        long pharmacyId,
        long id);

    [Get("/api/EmployeeControllerForAdmin/GetAll")]
    Task<List<EmployeeResponse>> GetAll(
        long pharmacyId,
        [Query] PaginationRequest paginationRequest);

    [Delete("/api/EmployeeControllerForAdmin/DeleteById")]
    Task<string> DeleteById(
        long pharmacyId,
        long id);

    [Get("/api/EmployeeControllerForAdmin/GetByName")]
    Task<List<EmployeeResponse>> GetByName(
        long pharmacyId,
        string name,
        [Query] PaginationRequest paginationRequest);


    [Get("/api/EmployeeControllerForAdmin/GetByAddress")]
    Task<List<EmployeeResponse>> GetByAddress(
        long pharmacyId,
        string address,
        [Query] PaginationRequest paginationRequest);


    [Get("/api/EmployeeControllerForAdmin/GetByNumber")]
    Task<List<EmployeeResponse>> GetByNumber(
        long pharmacyId,
        string number);


    [Get("/api/EmployeeControllerForAdmin/GetByEmail")]
    Task<EmployeeResponse> GetByEmail(
        long pharmacyId,
        string email);


    [Get("/api/EmployeeControllerForAdmin/GetBySalary")]
    Task<List<EmployeeResponse>> GetBySalary(
        long pharmacyId,
        decimal salary,
        [Query] PaginationRequest paginationRequest);


    [Get("/api/EmployeeControllerForAdmin/GetByPosition")]
    Task<List<EmployeeResponse>> GetByPosition(
        long pharmacyId,
        Position position,
        [Query] PaginationRequest paginationRequest);
}