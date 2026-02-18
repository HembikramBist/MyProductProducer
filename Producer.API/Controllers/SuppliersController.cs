using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/suppliers")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _Service;

        public SuppliersController(ISupplierService service)
        {
            _Service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSupplierRequest request)
        {
            var supplier = await _Service.CreateAsync(request.Name, request.ContactInfo, request.SupplierPhone);
           
           return Ok(supplier);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            
            return Ok(await  _Service.GetAllAsync());
        }
    }
}