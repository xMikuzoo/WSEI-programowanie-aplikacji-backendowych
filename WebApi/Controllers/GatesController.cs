using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GatesController(IParkingGateService service): ControllerBase
{

    [HttpGet]
    public  async Task<IActionResult> GetAllGates(int page = 1, int size = 10)
    {
        return Ok(await service.GetAll(page, size));
    }
}