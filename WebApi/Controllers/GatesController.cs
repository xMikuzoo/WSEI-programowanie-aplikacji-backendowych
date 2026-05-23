using AppCore.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GatesController(IParkingGateService service): ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllGates(int page = 1, int size = 10)
    {
        return Ok(await service.GetAll(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetGate(Guid id)
    {
        var dto = await service.GetById(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGate(CreateGateDto dto)
    {
        var result = await service.Add(dto);
        return CreatedAtAction(nameof(GetGate), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateGate(Guid id, UpdateGateDto dto)
    {
        var result = await service.Update(id, dto);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{gateId:guid}/captures")]
    public async Task<IActionResult> AddCapture(Guid gateId, CreateCameraCaptureDto dto)
    {
        var result = await service.AddCapture(gateId, dto);
        return CreatedAtAction(nameof(GetCaptures), new { gateId }, result);
    }

    [HttpGet("{gateId:guid}/captures")]
    public async Task<IActionResult> GetCaptures(Guid gateId)
    {
        var captures = await service.GetCaptures(gateId);
        return Ok(captures);
    }

    [HttpDelete("{gateId:guid}/captures/{captureId:guid}")]
    public async Task<IActionResult> DeleteCapture(Guid gateId, Guid captureId)
    {
        try
        {
            await service.DeleteCapture(gateId, captureId);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}