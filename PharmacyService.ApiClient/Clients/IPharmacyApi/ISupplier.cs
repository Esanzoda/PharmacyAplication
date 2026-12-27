using PharmacyService.Contract.Enums;
using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;
using Refit;

namespace PharmacyService.ApiClient.Clients.IPharmacyApi;

public interface ISupplier
{
    [Post("/api/Supplier/Add")]
    Task<SupplierResponse> Add(
        SupplierRequest request);

    [Put("/api/Supplier/Update")]
    Task<SupplierResponse> Update(long id,
        [Query] UpdateSupplierRequest request);

    [Patch("/api/Supplier/Update")]
    Task<SupplierResponse> UpdateEmail(long id,
        [Query] UpdateEmailRequest newEmail);

    [Patch("/api/Supplier/Update")]
    Task<SupplierResponse> UpdateVehicleType(long id,
        [Query] VehicleType vehicleType);

    [Patch("/api/Supplier/Update")]
    Task<string> UpdatePassword(long id,
        [Query] UpdatePasswordRequest updatePasswordRequest);

    [Delete("/api/Supplier/Delete")]
    Task<string> Delete(long id);

    [Get("/api/Supplier/Get")]
    Task<List<SupplierResponse>> Get(
        [Query] PaginationRequest paginationRequest);

    [Get("/api/Supplier/GetById")]
    Task<SupplierResponse> GetById(
        long id);
}