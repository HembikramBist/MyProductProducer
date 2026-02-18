using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.Interfaces;

namespace Producer.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/reports/sales")]
public class SalesReportController : ControllerBase
{
    private readonly ISalesReportService _salesReportService;

    public SalesReportController(ISalesReportService salesReportService)
    {
        _salesReportService = salesReportService;
    }

    [HttpGet("product-wise")]
    public async Task<IActionResult> ProductWise()
    {
        var report = await _salesReportService.GetProductSalesReportAsync();
        return Ok(report);
    }



}