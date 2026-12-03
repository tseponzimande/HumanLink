namespace HumanLink.Application.DTOs.Cases
{
    public class PublicCaseListItemDto
    {
        public Guid Id { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Nickname { get; set; }
        public int AgeWhenMissing { get; set; }
        public Gender Gender { get; set; }
        public CaseCategory Category { get; set; }
        public bool IsMinor { get; set; }
        public DateTime LastSeenAt { get; set; }
        public string Province { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int DaysMissing { get; set; }
        public string? MainPhotoUrl { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
