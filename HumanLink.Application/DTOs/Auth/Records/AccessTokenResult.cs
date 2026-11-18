namespace HumanLink.Application.DTOs.Auth.Records
{
    public record AccessTokenResult(string Token, DateTime ExpiresAt);
}
