namespace HumanLink.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwt;

        public TokenService(IOptions<JwtSettings> options)
        {
            _jwt = options.Value;
        }

        public AccessTokenResult GenerateAccessToken(User user, IList<string> roles)
        {
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Email, user.Email ?? string.Empty));
            claims.Add(new Claim(ClaimTypes.Name, (user.FirstName + " " + user.LastName).Trim()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            foreach (string role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

            SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor();
            descriptor.Subject = new ClaimsIdentity(claims);
            descriptor.Expires = expiresAt;
            descriptor.Issuer = _jwt.Issuer;
            descriptor.Audience = _jwt.Audience;
            descriptor.SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            JsonWebTokenHandler handler = new JsonWebTokenHandler();
            string token = handler.CreateToken(descriptor);

            AccessTokenResult result = new AccessTokenResult();
            result.Token = token;
            result.ExpiresAt = expiresAt;
            return result;
        }

        public string GenerateRefreshToken()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes);
        }

        public string HashToken(string token)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }

        public DateTime GetRefreshTokenExpiry()
        {
            return DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays);
        }
    }
}
