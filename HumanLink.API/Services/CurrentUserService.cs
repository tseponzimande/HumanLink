namespace HumanLink.API.Services
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

        public Guid? UserId
        {
            get
            {
                var value = Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                return Guid.TryParse(value, out var id) ? id : null;
            }
        }

        public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);

        public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

        public bool IsInRole(string role) => Principal?.IsInRole(role) ?? false;

        public Guid GetRequiredUserId()
        {
            return UserId ?? throw new UnauthorizedException();
        }
    }
}
