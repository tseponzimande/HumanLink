namespace HumanLink.Application.DTOs.Moderation
{
    public class ModerationCaseListItemDto
    {
        public Guid Id { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public CaseStatus Status { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int AgeWhenMissing { get; set; }
        public CaseCategory Category { get; set; }
        public bool IsMinor { get; set; }
        public DateTime LastSeenAt { get; set; }
        public string Province { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int PhotoCount { get; set; }
        public string? MainPhotoUrl { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}
