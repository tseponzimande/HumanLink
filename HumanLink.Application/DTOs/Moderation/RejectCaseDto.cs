namespace HumanLink.Application.DTOs.Moderation
{
    public class RejectCaseDto
    {
        [Required(ErrorMessage = "Please give a reason so the owner knows what to fix.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "The reason must be between 10 and 1000 characters.")]
        public string Reason { get; set; } = string.Empty;
    }
}
