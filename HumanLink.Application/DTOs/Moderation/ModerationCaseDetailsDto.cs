namespace HumanLink.Application.DTOs.Moderation
{
    public class ModerationCaseDetailsDto
    {
        public CaseDetailsDto Case { get; set; } = new();
        public CaseOwnerDto Owner { get; set; } = new();
        public int OwnerTotalCases { get; set; }
        public string? ReviewedByName { get; set; }
    }
}
