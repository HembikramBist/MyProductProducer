using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;
using System;
using System.Threading.Tasks;

namespace Producer.Application.Services
{
    public class SaleReturnService : ISaleReturnService
    {
        private readonly ISaleRepository _saleRepo;
        private readonly ISalesReturnRepo _returnRepo;

        public SaleReturnService(ISaleRepository saleRepo, ISalesReturnRepo returnRepo)
        {
            _saleRepo = saleRepo;
            _returnRepo = returnRepo;
        }

        public async Task<SaleReturnResponse> ReturnSaleAsync(CreateSaleReturnRequest request)
        {
            // 1️ Get the sale
            var sale = await _saleRepo.GetByIdAsync(request.SaleId);
            if (sale == null)
                throw new Exception("Sale Id not found");

            // 2️ Check customer
            if (sale.CostumerId != request.CustomerId)
                throw new Exception("Customer mismatch");

            // 3️ Check returnable quantity
            var alreadyReturned = await _returnRepo.GetTotalReturnedQtyAsync(request.SaleId);
            var soldQty = sale.QuantitySold; 

            if (request.QuantityReturned > soldQty - alreadyReturned)
                throw new Exception("Return quantity exceeds sold quantity");

            // 4️ Create SaleReturn
            var saleReturn = new SaleReturn
            {
                SaleId = sale.Id,
                CustomerId = sale.CostumerId,
                QuantityReturned = request.QuantityReturned,
                Reason = request.Reason,
                ReturnDate = DateTime.UtcNow
               
            };

            var saved = await _returnRepo.AddAsync(saleReturn);

            // 5️ Return DTO
            return new SaleReturnResponse
            {
                ReturnId = saved.Id,
                SaleId = sale.Id,
                ProductName = sale.Product?.Name ?? "Unknown Product",
                QuantityReturned = saved.QuantityReturned,
                CustomerName = sale.Costumer?.Name ?? "Unknown Customer",
                ReturnDate = saved.ReturnDate
            };
        }
    }
}
