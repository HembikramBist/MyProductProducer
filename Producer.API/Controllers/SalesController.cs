using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Controllers;
[Authorize(Roles = "Admin,sales")]
[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
    private readonly ISaleService  _saleService;
    
    public SalesController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpPost]
    public async Task<IActionResult> Sell([FromBody] CreateSaleRequest request)
    {
        var sale = await _saleService.SellProductAsync(request);
        return Ok(  sale);
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        var sales = await _saleService.GetAllSalesAsync(); // await here
        return Ok(sales);
    }
    

}