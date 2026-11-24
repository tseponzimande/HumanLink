namespace HumanLink.Application.DTOs.Users
{
    public class DeactivateAccountDto
    {
        [Required(ErrorMessage = "Please enter your password to confirm.")]
        public string Password { get; set; } = string.Empty;
    }
}
