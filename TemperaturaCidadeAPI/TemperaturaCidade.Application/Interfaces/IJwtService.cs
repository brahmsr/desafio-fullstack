using TemperaturaCidade.Domain.Entities;

namespace TemperaturaCidade.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
