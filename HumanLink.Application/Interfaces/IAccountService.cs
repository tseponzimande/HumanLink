namespace HumanLink.Application.Interfaces
{
    public interface IAccountService
    {
        Task SendConfirmationEmailAsync(User user, CancellationToken cancellationToken = default);
        Task ConfirmEmailAsync(ConfirmEmailDto dto, CancellationToken cancellationToken = default);
        Task ResendConfirmationEmailAsync(string email, CancellationToken cancellationToken = default);
        Task ForgotPasswordAsync(string email, CancellationToken cancellationToken = default);
        Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default);
        Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto, CancellationToken cancellationToken = default);
    }
}
