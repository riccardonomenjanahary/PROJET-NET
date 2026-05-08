using RealTimeStream.Domain.Entities;

namespace RealTimeStream.Application.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}