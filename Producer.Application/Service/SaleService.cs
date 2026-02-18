using Producer.Application.DTOs;
using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Application.Services;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductionRepository _productionRepo;
    private readonly ICostumerRepository _costumerRepository;

    public SaleService(
        ISaleRepository saleRepository,
        IProductionRepository productionRepo,
        ICostumerRepository costumerRepository)
    {
        _saleRepository = saleRepository;
        _productionRepo = productionRepo;
        _costumerRepository = costumerRepository;
    }

    public async Task<SaleResponse> SellProductAsync(CreateSaleRequest request)
    {
        // 1️ Get productions
        var productions = await _productionRepo.GetProductionsAsync();

        var totalProduced = productions
            .Where(p => p.ProductId == request.ProductId)
            .Sum(p => p.QuantityProduced);

        // 2️ Get sales
        var sales = await _saleRepository.GetAllSalesAsync();

        var totalSold = sales
            .Where(s => s.ProductId == request.ProductId)
            .Sum(s => s.QuantitySold);

        var availableStock = totalProduced - totalSold;

        if (availableStock < request.Quantity)
            throw new Exception("Insufficient Product Stock to Sell");

        // 3️ Get or create customer
        Costumer costumer;

        if (request.CustomerId.HasValue)
        {
            costumer = await _costumerRepository.GetByIdAsync(request.CustomerId.Value)
                       ?? throw new Exception("Customer not found");
        }
        else if (!string.IsNullOrWhiteSpace(request.CustomerName))
        {
            costumer = new Costumer { Name = request.CustomerName };
            await _costumerRepository.AddAsync(costumer);
        }
        else
        {
            throw new Exception("CustomerId or CustomerName is required");
        }

        // 4️ Create sale
        var sale = new Sale
        {
            ProductId = request.ProductId,
            QuantitySold = request.Quantity,
            SalingPrice = request.SellingPrice,
            SaleDate = DateTime.UtcNow,
            CostumerId = costumer.Id
        };

        var savedSale = await _saleRepository.AddSaleAsync(sale);

        return new SaleResponse
        {
            SaleId = savedSale.Id,
            ProductId = savedSale.ProductId,
            ProductName = savedSale.Product?.Name ?? "Unknown Product",
            QuantitySold = savedSale.QuantitySold,
            SellingPrice = savedSale.SalingPrice,
            SaleDate = savedSale.SaleDate,
            CustomerName = costumer.Name
        };
    }

    public async Task<List<SaleResponse>> GetAllSalesAsync()
    {
        var sales = await _saleRepository.GetAllSalesAsync();

        return sales.Select(s => new SaleResponse
        {
            SaleId = s.Id,
            ProductId = s.ProductId,
            ProductName = s.Product?.Name ?? "Unknown Product",
            QuantitySold = s.QuantitySold,
            SellingPrice = s.SalingPrice,
            SaleDate = s.SaleDate,
            CustomerName = s.Costumer?.Name ?? "Unknown Customer"
        }).ToList();
    }
}