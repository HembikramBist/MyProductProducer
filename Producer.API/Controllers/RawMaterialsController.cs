using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/raw-materials")]
public class RawMaterialsController : ControllerBase
{
    
    private readonly IRawMaterialService _service;

    public RawMaterialsController(IRawMaterialService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateRawMaterialRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MaterialName))
            return BadRequest(new { message = "MaterialName is required." });

        var material = await _service.CreateAsync(request.MaterialName);
        return Ok(material);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }
}