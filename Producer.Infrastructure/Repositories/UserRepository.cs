
using Microsoft.EntityFrameworkCore;
using Producer.Core.Entities;

using Producer.Application.Interfaces;
using Producer.Infrastructure.DATA;

namespace Producer.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
  
        public async Task<User> AddAsync(User user)
        {
            _context.Users.Add(user);
          await  _context.SaveChangesAsync();
            return user;
        }
       
    }
}
