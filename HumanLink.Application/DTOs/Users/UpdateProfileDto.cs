namespace HumanLink.Application.DTOs.Users
{
    public class UpdateProfileDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Phone number is not valid.")]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        public string? Province { get; set; }

        [StringLength(100)]
        public string? City { get; set; }
    }
}
