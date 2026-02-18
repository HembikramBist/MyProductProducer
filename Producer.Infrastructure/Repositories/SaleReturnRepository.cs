using Microsoft.EntityFrameworkCore;
using Producer.Application.Interfaces;
using Producer.Core.Entities;
using Producer.Infrastructure.DATA;
using System.Linq;
using System.Threading.Tasks;

namespace Producer.Infrastructure.Repositories
{
    public class SaleReturnRepository : ISalesReturnRepo
    {
        private readonly ApplicationDbContext _dbContext;

        public SaleReturnRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<SaleReturn> AddAsync(SaleReturn saleReturn)
        {
            await _dbContext.SaleReturns.AddAsync(saleReturn);
            await _dbContext.SaveChangesAsync();
            return saleReturn;
        }

        public async Task<int> GetTotalReturnedQtyAsync(int saleId)
        {
            return await _dbContext.SaleReturns
                .Where(r => r.SaleId == saleId)
                .Select(r => (int?)r.QuantityReturned)
                .SumAsync() ?? 0;
        }
    }
}