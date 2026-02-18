using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Producer.Application.DTOs;
using Producer.Application.Interfaces;

namespace Producer.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/sales/returns")]

public class SalesReturnController : ControllerBase
{
    
    private readonly ISaleReturnService _saleReturnService;

        public SalesReturnController(ISaleReturnService saleReturnService)
        {
            _saleReturnService = saleReturnService;
        }

        /// <summary>
        /// Return a sale (customer returning a product)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReturnSale([FromBody] CreateSaleReturnRequest request)
        {
            try
            {
                // Basic validation
                if (request.SaleId <= 0)
                    return BadRequest(new { message = "SaleId is required" });
                if (request.CustomerId <= 0)
                    return BadRequest(new { message = "CustomerId is required" });
                if (request.QuantityReturned <= 0)
                    return BadRequest(new { message = "QuantityReturned must be greater than 0" });
                if (string.IsNullOrWhiteSpace(request.Reason))
                    return BadRequest(new { message = "Reason is required" });

                var result = await _saleReturnService.ReturnSaleAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                return BadRequest(new { message = ex.Message });
            }
        }   

        /// <summary>
        /// Optional: Get all sale returns (if you want to list them)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllSaleReturns()
        {
            try
            {
                // Assuming you will create a service method to fetch all returns
                // var returns = await _saleReturnService.GetAllReturnsAsync();
                // return Ok(returns);

                return Ok("Endpoint ready for future implementation.");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
}