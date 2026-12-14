using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;
using Refit;

namespace PharmacyService.ApiClient.Clients.IPharmacyApi;

public interface IBossPharmacy
{
    [Post("/api/Boss/Add")]
    Task<BossPharmacyResponse> Add(
        BossPharmacyRequest bossPharmacyRequest);

    [Patch("/api/Boss/Update")]
    Task<BossPharmacyResponse> Update(long id,
        [Query] UpdateBossPharmacyRequest bossPharmacyRequest);

    [Patch("/api/Boss/UpdatePassword")]
    Task<string> UpdatePassword(long id,
        [Query] UpdatePasswordRequest updatePasswordRequest);

    [Delete("/api/Boss/Delete")]
    Task<string> Delete(long id);

    [Get("/api/Boss/GetById")]
    Task<BossPharmacyResponse> GetById(long id);

    [Get("/api/Boss/GetBosses")]
    Task<List<BossPharmacyResponse>> GetBosses(
        [Query] PaginationRequest paginationRequest);
}