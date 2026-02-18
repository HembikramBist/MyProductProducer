using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;

namespace Producer.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/material-purchases")]
    public class MaterialPurchasesController : ControllerBase
    {
        private readonly IRawMaterialPurchaseService _service;

        public MaterialPurchasesController(IRawMaterialPurchaseService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MaterialPurchaseRequest request)
        {
            var result = await _service.CreateAsync(request);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }
    }
}