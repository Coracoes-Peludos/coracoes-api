using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes;

[ApiController]
[Route("api/ping")]
public class PingController : Controller
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "ok", message = "Backend ativo!", time = DateTime.UtcNow });
    }
}
