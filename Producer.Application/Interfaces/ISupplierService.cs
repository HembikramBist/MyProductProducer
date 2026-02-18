using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface ISupplierService
{
    Task<List<Supplier>> GetAllAsync();
    Task<Supplier?> GetByIdAsync(int id);
    Task<Supplier> CreateAsync(string name, string contactInfo, int phone);
}