using HumanLink.Application.DTOs.Auth.Requests;
using HumanLink.Application.DTOs.Auth.Response;

namespace HumanLink.Application.Services
{
    public class AuthService(UserManager<User> userManager, ITokenService tokenService, IUnitOfWork unitOfWork, IMapper mapper, ILogger<AuthService> logger ) : IAuthService
    {
        #region Properties and fields

        private readonly UserManager<User> _userManager = userManager;
        private readonly ITokenService _tokenService = tokenService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<AuthService> _logger = logger;
        #endregion

        #region Register

        public async Task<UserDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                dto.Email = dto.Email.Trim();

                var existingUser = await _userManager.FindByEmailAsync(dto.Email);
                if (existingUser != null)
                    throw new ConflictException(ErrorMessages.EmailAlreadyRegistered);

                var user = _mapper.Map<User>(dto);

                var createResult = await _userManager.CreateAsync(user, dto.Password);
                if (!createResult.Succeeded)
                    throw new BadRequestException(string.Join(" ", createResult.Errors.Select(e => e.Description)));

                var roleResult = await _userManager.AddToRoleAsync(user, Roles.User);
                if (!roleResult.Succeeded)
                    throw new InvalidOperationException("Could not assign the default role to the new user.");

                var userDto = _mapper.Map<UserDto>(user);
                userDto.role = [Roles.User];
                return userDto;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Login

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string? ipAddress, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(dto.Email.Trim())
                    ?? throw new UnauthorizedException(ErrorMessages.InvalidCredentials);

                if (await _userManager.IsLockedOutAsync(user))
                    throw new ForbiddenException(ErrorMessages.AccountLockedOut);

                if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                {
                    await _userManager.AccessFailedAsync(user);
                    throw new UnauthorizedException(ErrorMessages.InvalidCredentials);
                }

                await _userManager.ResetAccessFailedCountAsync(user);

                if (!user.IsActive)
                    throw new ForbiddenException(ErrorMessages.AccountDeactivated);

                if (!user.EmailConfirmed)
                    throw new ForbiddenException(ErrorMessages.EmailNotConfirmed);

                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                return await IssueTokensAsync(user, ipAddress, null, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Occured {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Refresh and logout

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokenHash = _tokenService.HashToken(refreshToken);

                var storedToken = await _unitOfWork.Token.GetByTokenHashAsync(tokenHash, cancellationToken)
                    ?? throw new UnauthorizedException(ErrorMessages.InvalidRefreshToken);

                if (!storedToken.IsActive)
                    throw new UnauthorizedException(ErrorMessages.InvalidRefreshToken);

                var user = storedToken.User;

                if (!user.IsActive)
                    throw new ForbiddenException(ErrorMessages.AccountDeactivated);

                if (await _userManager.IsLockedOutAsync(user))
                    throw new ForbiddenException(ErrorMessages.AccountLockedOut);

                return await IssueTokensAsync(user, ipAddress, storedToken, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to refresh token {refreshToken}");
                throw;
            }
        }

        public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            try
            {
                var tokenHash = _tokenService.HashToken(refreshToken);
                var storedToken = await _unitOfWork.Token.GetByTokenHashAsync(tokenHash, cancellationToken);

                if (storedToken == null || storedToken.IsRevoked)
                    return;

                storedToken.RevokedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured {ex.Message}");
                throw;
            }
        }

        public async Task LogoutAllAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.Token.RevokeAllForUserAsync(userId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        #endregion

        #region Helpers

        private async Task<AuthResponseDto> IssueTokensAsync(User user, string? ipAddress, RefreshToken? tokenToReplace, CancellationToken cancellationToken)
        {
            try
            {
                var roles = await _userManager.GetRolesAsync(user);

                var accessToken = _tokenService.GenerateAccessToken(user, roles);
                var rawRefreshToken = _tokenService.GenerateRefreshToken();
                var refreshTokenHash = _tokenService.HashToken(rawRefreshToken);
                var refreshTokenExpiry = _tokenService.GetRefreshTokenExpiry();

                if (tokenToReplace != null)
                {
                    tokenToReplace.RevokedAt = DateTime.UtcNow;
                    tokenToReplace.ReplacedByTokenHash = refreshTokenHash;
                }

                await _unitOfWork.Token.AddAsync(new RefreshToken
                {
                    UserId = user.Id,
                    TokenHash = refreshTokenHash,
                    ExpiresAt = refreshTokenExpiry,
                    CreatedByIp = ipAddress
                }, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var userDto = _mapper.Map<UserDto>(user);
                userDto.role = roles.ToList();

                return new AuthResponseDto
                {
                    AccessToken = accessToken.Token,
                    AccessTokenExpiresAt = accessToken.ExpiresAt,
                    RefreshToken = rawRefreshToken,
                    RefreshTokenExpiresAt = refreshTokenExpiry,
                    User = userDto
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Occured: {ex.Message}");
                throw;
            }
        }

        #endregion
    }
}
