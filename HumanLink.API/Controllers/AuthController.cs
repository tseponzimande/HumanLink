namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService, IAccountService accountService, ICurrentUserService currentUser) : ControllerBase
    {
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

            return StatusCode(StatusCodes.Status201Created,
                ApiResponse<UserDto>.SuccessResponse(user, "Registration successful."));
        }

        /// <summary>
        /// Login
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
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
        [ProducesResponseType(StatusCodes.Status200OK)]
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
        [ProducesResponseType(StatusCodes.Status200OK)]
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("logout-all")]
        [Authorize]
        public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
        {
            await authService.LogoutAllAsync(currentUser.GetRequiredUserId(), cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Logged out from all devices."));
        }


        /// <summary>
        /// ConfirmEmail
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("confirm-email")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailDto dto, CancellationToken cancellationToken)
        {
            await accountService.ConfirmEmailAsync(dto, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Email confirmed. You can now log in."));
        }

        /// <summary>
        /// ResendConfirmation
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("resend-confirmation")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendConfirmation([FromBody] EmailRequestDto dto, CancellationToken cancellationToken)
        {
            await accountService.ResendConfirmationEmailAsync(dto.Email, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("If this account exists and is not confirmed yet, a new confirmation email has been sent."));
        }

        /// <summary>
        /// ForgotPassword
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] EmailRequestDto dto, CancellationToken cancellationToken)
        {
            await accountService.ForgotPasswordAsync(dto.Email, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse(
                "If an account with that email exists, a password reset link has been sent."));
        }

        /// <summary>
        /// ResetPassword
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto, CancellationToken cancellationToken)
        {
            await accountService.ResetPasswordAsync(dto, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Password reset successful. You can now log in."));
        }

        /// <summary>
        /// ChangePassword
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto, CancellationToken cancellationToken)
        {
            await accountService.ChangePasswordAsync(currentUser.GetRequiredUserId(), dto, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Password changed. Please log in again."));
        }


        /// <summary>
        /// GetIpAddress
        /// </summary>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        private string? GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }
    }
}