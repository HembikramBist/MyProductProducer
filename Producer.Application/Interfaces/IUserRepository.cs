using Producer.Core.Entities;

namespace Producer.Application.Interfaces
{
    public interface IUserRepository  
    {
       Task< List<User>> GetAllUsersAsync();  
        Task<User> AddAsync (User user);
       
    }
}