using Auth.Domain.Entities.User;
using System.Security.Claims;

namespace Auth.Applicaton.Services;
public interface IJwtService
{
    Task<string> GenerateTokenAsync(AppUser user, IList<string> roles, IList<string> permissions, Guid? sessionId = null);
    ClaimsPrincipal? ValidateToken(string token);
    string GenerateRefreshToken();
    string ExtractSessionIdFromToken(string token);
    Task<bool> ValidateRefreshTokenAsync(string refreshToken, Guid userId);
}
