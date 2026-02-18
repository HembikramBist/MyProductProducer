using Producer.Application.Interfaces;
using Producer.Core.Entities;
using Producer.Infrastructure.DATA;

namespace Producer.Infrastructure.Repositories;

public class CoustumerRepository : ICostumerRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CoustumerRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Costumer?> GetByIdAsync(int id)
    {
        return await _dbContext.Costumers.FindAsync(id);
    }
    public async Task AddAsync(Costumer costumer)
    {
        _dbContext.Costumers.Add(costumer);
       await _dbContext.SaveChangesAsync();
       
    }
}