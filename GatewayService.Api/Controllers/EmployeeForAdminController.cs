using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyService.ApiClient.Clients.IPharmacyApi;
using PharmacyService.Contract.Enums;
using PharmacyService.Contract.Request;
using PharmacyService.Contract.Response;


namespace GatewayService.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
[Authorize(Roles = $"{nameof(Position.AdminPharmacy)},{nameof(Role.BossPharmacy)}")]
public class EmployeeForAdminController(IEmployeeForAdmin employeeForAdmin) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<EmployeeResponse>> Add([FromBody] EmployeeRequest request)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.Add(request, pharmacyId);
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<EmployeeResponse>> UpdateSalary(long employeeId, decimal newSalary)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.UpdateSalary(pharmacyId, employeeId, newSalary);
        return Ok(response);
    }

    [HttpPatch]
    public async Task<ActionResult<EmployeeResponse>> UpdatePosition(long employeeId, Position newPosition)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.UpdatePosition(pharmacyId, employeeId, newPosition);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<ActionResult<EmployeeResponse>>> GetById(long id)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetById(pharmacyId, id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> GetAll(
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetAll(pharmacyId, paginationRequest);
        return Ok(response);
    }

    [HttpDelete]
    public async Task<ActionResult<string>> DeleteById(long id)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.DeleteById(pharmacyId, id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> GetByName(string name,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetByName(pharmacyId, name, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> GetByAddress(
        string address,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetByAddress(pharmacyId,
            address, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> GetByNumber(string number)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetByNumber(pharmacyId, number);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<EmployeeResponse>> GetByEmail(string email)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetByEmail(pharmacyId, email);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> GetBySalary(decimal salary,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetBySalary(pharmacyId,
            salary, paginationRequest);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> GetByPosition(Position position,
        [FromQuery] PaginationRequest paginationRequest)
    {
        var pharmacyId = long.Parse(User.FindFirstValue("PharmacyId")!);
        var response = await employeeForAdmin.GetByPosition(pharmacyId,
            position, paginationRequest);
        return Ok(response);
    }
}