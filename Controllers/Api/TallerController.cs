using Microsoft.AspNetCore.Mvc;

namespace citt_lms.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class TallerController: ControllerBase
{
    [HttpGet]
    public IActionResult Talleres ()

    {
        return Ok();
    }

    [HttpGet("{id}")]
    public IActionResult Talleres(string id)
    {
        return Ok();
    }
}