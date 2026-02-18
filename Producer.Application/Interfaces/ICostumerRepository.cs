using Producer.Core.Entities;

namespace Producer.Application.Interfaces;

public interface ICostumerRepository
{
    Task<Costumer?>  GetByIdAsync(int id);
    Task AddAsync(Costumer customer);

}