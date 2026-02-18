using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.Interfaces;

namespace Producer.Controllers;

[Authorize(Roles  = "Admin")]
[ApiController]
[Route("api/reports")]

public class ReportsController : ControllerBase
{
    
    private readonly IRawMaterialReportService _reportService;

    public ReportsController(IRawMaterialReportService reportService)
    {
        _reportService = reportService;
        
    }

    [HttpGet("raw-material-supplier-usage")]
    public async Task<IActionResult> Get([FromQuery] int? rawMaterialId)
    {
        var report = await _reportService.GetSupplierUsageAsync(rawMaterialId);
        return Ok(report);
    }
    
    
    
}