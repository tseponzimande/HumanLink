using System.Diagnostics;

namespace HumanLink.Application.Services
{
    public class AccountService(UserManager<User> userManager, IEmailService emailService, IUnitOfWork unitOfWork, IOptions<AppSettings> appSettings,
        ILogger<AccountService> logger) : IAccountService
    {
        #region Properties and fields

        private readonly UserManager<User> _userManager = userManager;
        private readonly IEmailService _emailService = emailService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly AppSettings _appSettings = appSettings.Value;
        private readonly ILogger<AccountService> _logger = logger;

        #endregion

        #region Email confirmation

        public async Task SendConfirmationEmailAsync(User user, CancellationToken cancellationToken = default)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = BuildLink("confirm-email", $"userId={user.Id}&token={UrlTokenHelper.Encode(token)}");

            await TrySendAsync(user.Email!, "Confirm your HumanLink email", EmailTemplates.ConfirmEmail(user.FirstName, link), cancellationToken);
        }

        public async Task ConfirmEmailAsync(ConfirmEmailDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(dto.UserId.ToString()) ?? throw new BadRequestException(ErrorMessages.InvalidConfirmationLink);

                if (user.EmailConfirmed)
                    return;

                var token = UrlTokenHelper.Decode(dto.Token) ?? throw new BadRequestException(ErrorMessages.InvalidConfirmationLink);

                var result = await _userManager.ConfirmEmailAsync(user, token);
                if (!result.Succeeded)
                    throw new BadRequestException(ErrorMessages.InvalidConfirmationLink);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Occured : {ex.Message}");
            }
        }

        public async Task ResendConfirmationEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email.Trim());

                if (user != null && user.IsActive && !user.EmailConfirmed)
                    await SendConfirmationEmailAsync(user, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Occured : {ex.Message}");
            }
        }

        #endregion

        #region Forgot and reset password

        public async Task ForgotPasswordAsync(string email, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email.Trim());

                if (user == null || !user.IsActive)
                    return;

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var link = BuildLink("reset-password", $"email={Uri.EscapeDataString(user.Email!)}&token={UrlTokenHelper.Encode(token)}");

                await TrySendAsync(user.Email!, "Reset your HumanLink password", EmailTemplates.ResetPassword(user.FirstName, link), cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Occured : {ex.Message}");
            }
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(dto.Email.Trim());
                if (user == null || !user.IsActive)
                    throw new BadRequestException(ErrorMessages.InvalidResetLink);

                var token = UrlTokenHelper.Decode(dto.Token) ?? throw new BadRequestException(ErrorMessages.InvalidResetLink);

                var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
                if (!result.Succeeded)
                {
                    if (result.Errors.Any(e => e.Code == "InvalidToken"))
                        throw new BadRequestException(ErrorMessages.InvalidResetLink);

                    throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));
                }

                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);

                if (!user.EmailConfirmed)
                {
                    user.EmailConfirmed = true;
                    await _userManager.UpdateAsync(user);
                }

                await RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
            }
        }

        #endregion

        #region Change password

        public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException(ErrorMessages.UserNotFound);

                var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
                if (!result.Succeeded)
                {
                    if (result.Errors.Any(e => e.Code == "PasswordMismatch"))
                        throw new BadRequestException(ErrorMessages.IncorrectCurrentPassword);

                    throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));
                }

                await RevokeAllRefreshTokensAsync(user.Id, cancellationToken);
            }
            catch(Exception ex)
            {
                _logger.LogError($"Error Occured : {ex.Message}");
            }
        }

        #endregion

        #region Helpers

        private string BuildLink(string path, string query)
        {
            return $"{_appSettings.FrontendBaseUrl.TrimEnd('/')}/{path}?{query}";
        }

        private async Task RevokeAllRefreshTokensAsync(Guid userId, CancellationToken cancellationToken)
        {
            await _unitOfWork.Token.RevokeAllForUserAsync(userId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task TrySendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken)
        {
            try
            {
                await _emailService.SendAsync(toEmail, subject, htmlBody, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send email '{Subject}' to {Email}", subject, toEmail);
            }
        }

        #endregion
    }
}
