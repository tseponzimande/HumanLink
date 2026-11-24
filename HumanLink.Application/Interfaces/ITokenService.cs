namespace HumanLink.Application.Interfaces
{
    public interface ITokenService
    {
        AccessTokenResult GenerateAccessToken(User user, IList<string> roles);
        string GenerateRefreshToken();
        string HashToken(string token);
        DateTime GetRefreshTokenExpiry();
    }
}
