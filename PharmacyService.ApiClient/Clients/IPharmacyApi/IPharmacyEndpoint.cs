using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;
using Refit;

namespace PharmacyService.ApiClient.Clients.IPharmacyApi;

public interface IPharmacyEndpoint
{
    [Patch("/api/Pharmacy/Update")]
    Task<PharmacyResponse> Update(long id,
        [Query] UpdatePharmacyRequest updatePharmacyRequest);
}