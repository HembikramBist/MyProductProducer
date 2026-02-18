using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;

namespace Producer.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/production")]
    public class ProductionController : ControllerBase
    {
        private readonly IProductionService _service;

        public ProductionController(IProductionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Produce(CreateProductionRequest request)
        {
            var result = await _service.ProduceAsync(request);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
    }
}