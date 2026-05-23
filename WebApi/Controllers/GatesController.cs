using System.Security.Claims;
using AppCore.Authorization;
using AppCore.DTOs;
using AppCore.Identity;
using AppCore.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GatesController(IParkingGateService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = nameof(AppPolicies.RegisteredUser))]
    public async Task<IActionResult> GetAllGates(int page = 1, int size = 10)
    {
        return Ok(await service.GetAll(page, size));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = nameof(AppPolicies.RegisteredUser))]
    public async Task<IActionResult> GetGate(Guid id)
    {
        var dto = await service.GetById(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    [Authorize(Policy = nameof(AppPolicies.ParkingOperator))]
    public async Task<IActionResult> CreateGate(CreateGateDto dto)
    {
        var result = await service.Add(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetGate), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(AppPolicies.ParkingOperator))]
    public async Task<IActionResult> UpdateGate(Guid id, UpdateGateDto dto)
    {
        var result = await service.Update(id, dto, CurrentUserId, IsAdmin);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = nameof(AppPolicies.ParkingOperator))]
    public async Task<IActionResult> ChangeOperationalStatus(Guid id, [FromBody] bool isOperational)
    {
        var result = await service.UpdateOperationalStatus(id, isOperational, CurrentUserId, IsAdmin);
        return Ok(result);
    }

    [HttpPost("{gateId:guid}/captures")]
    [Authorize(Policy = nameof(AppPolicies.ParkingOperator))]
    public async Task<IActionResult> AddCapture(Guid gateId, CreateCameraCaptureDto dto)
    {
        var result = await service.AddCapture(gateId, dto, CurrentUserId);
        return CreatedAtAction(nameof(GetCaptures), new { gateId }, result);
    }

    [HttpGet("{gateId:guid}/captures")]
    [Authorize(Policy = nameof(AppPolicies.RegisteredUser))]
    public async Task<IActionResult> GetCaptures(Guid gateId)
    {
        var captures = await service.GetCaptures(gateId);
        return Ok(captures);
    }

    [HttpDelete("{gateId:guid}/captures/{captureId:guid}")]
    [Authorize(Policy = nameof(AppPolicies.ParkingOperator))]
    public async Task<IActionResult> DeleteCapture(Guid gateId, Guid captureId)
    {
        await service.DeleteCapture(gateId, captureId, CurrentUserId, IsAdmin);
        return NoContent();
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private bool IsAdmin => User.IsInRole(UserRole.Administrator.ToString());
}
