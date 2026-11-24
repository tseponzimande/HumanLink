namespace HumanLink.Application.DTOs.Auth.Requests
{
    public class ConfirmEmailDto
    {
        [Required(ErrorMessage = "User id is required.")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Token is required.")]
        public string Token { get; set; } = string.Empty;
    }
}
