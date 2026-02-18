using Producer.Application.Interfaces;
using Producer.Core.Entities;

namespace Producer.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repo;

    public SupplierService(ISupplierRepository repo)
    {
        _repo = repo;
    }

    public async Task<Supplier> CreateAsync(string name, string contactInfo, int phone)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(" supplier name cannot be empty");

        var supplier = new Supplier
        {
            Name = name,
            ContactInfo = contactInfo,
            SupplierPhone = phone
        };
        
        return await _repo.AddAsync(supplier);
    }
    
    
    public async Task<List<Supplier>> GetAllAsync()
    {
        return await _repo.GetAllAsync();
    }

    public Task<Supplier?> GetByIdAsync(int id)
    {
        return _repo.GetByIdAsync(id);
    }
}