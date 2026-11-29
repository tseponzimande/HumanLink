namespace HumanLink.Application.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? Principal
        {
            get { return _httpContextAccessor.HttpContext?.User; }
        }

        public Guid? UserId
        {
            get
            {
                Claim? claim = Principal?.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null)
                {
                    return null;
                }

                Guid id;
                if (Guid.TryParse(claim.Value, out id))
                {
                    return id;
                }

                return null;
            }
        }

        public string? Email
        {
            get { return Principal?.FindFirst(ClaimTypes.Email)?.Value; }
        }

        public bool IsAuthenticated
        {
            get
            {
                if (Principal == null || Principal.Identity == null)
                {
                    return false;
                }

                return Principal.Identity.IsAuthenticated;
            }
        }

        public bool IsInRole(string role)
        {
            if (Principal == null)
            {
                return false;
            }

            return Principal.IsInRole(role);
        }

        public Guid GetRequiredUserId()
        {
            Guid? id = UserId;
            if (id == null)
            {
                throw new UnauthorizedException();
            }

            return id.Value;
        }
    }
}
