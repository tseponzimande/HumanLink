namespace HumanLink.Application.DTOs.Auth.Requests
{
    public class EmailRequestDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not valid.")]
        public string Email { get; set; } = string.Empty;
    }
}
