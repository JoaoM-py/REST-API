using Microsoft.AspNetCore.Mvc;

namespace MinhaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculatorController : ControllerBase
{
    private readonly CalculatorService _service;

    public CalculatorController(CalculatorService service)
    {
        _service = service;
    }

    [HttpGet("somar")]
    public async Task<IActionResult> Somar(int a, int b)
    {
        var result = await _service.Somar(a, b);
        return Ok(new { resultado = result });
    }
}