using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;

namespace Producer.Controllers;
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/Purchase-returns")]
public class RawMaterialReturnController : ControllerBase
{
    private readonly IMaterialReturnService _returnService;
   
    
    public RawMaterialReturnController(IMaterialReturnService returnService)
    {
        _returnService = returnService;
      
    }

   [HttpPost]
   public async Task<IActionResult> Return([FromBody] MaterialReturnRequest request)
   {
       
       return Ok(await _returnService.ReturnAsync(request));
   }
   
   [HttpGet]
   public async Task<IActionResult> GetAll()
   {
       return Ok(await _returnService.GetAllAsync());
   }
}