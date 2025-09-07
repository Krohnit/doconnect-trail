using DoConnect.Models;

namespace DoConnect.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        int? GetUserIdFromToken(string token);
        bool ValidateToken(string token);
    }
}
