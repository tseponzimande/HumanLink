namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        #region Methods

        /// <summary>
        /// Register
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken cancellationToken)
        {
            var user = await authService.RegisterAsync(dto, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, ApiResponse<UserDto>.SuccessResponse(user, "Registration successful."));
        }


        /// <summary>
        /// Login
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken cancellationToken)
        {
            var result = await authService.LoginAsync(dto, GetIpAddress(), cancellationToken);

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Login successful."));
        }


        /// <summary>
        /// Refresh
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await authService.RefreshTokenAsync(dto.RefreshToken, GetIpAddress(), cancellationToken);

            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Token refreshed."));
        }

        /// <summary>
        /// Logout
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto dto, CancellationToken cancellationToken)
        {
            await authService.LogoutAsync(dto.RefreshToken, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Logged out successfully."));
        }


        /// <summary>
        /// LogoutAll
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="UnauthorizedException"></exception>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("logout-all")]
        [Authorize]
        public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdClaim, out var userId))
                throw new UnauthorizedException();

            await authService.LogoutAllAsync(userId, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Logged out from all devices."));
        }

        private string? GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }

        #endregion
    }
}
