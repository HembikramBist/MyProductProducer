using Producer.Core.Entities;
namespace Producer.Application.Interfaces;

public interface IJwtService
{
    string GenerateJwtToken(User user);
}