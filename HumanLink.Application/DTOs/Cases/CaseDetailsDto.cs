namespace HumanLink.Application.DTOs.Cases
{
    public class CaseDetailsDto
    {
        public Guid Id { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public CaseStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsMinor { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Nickname { get; set; }
        public int AgeWhenMissing { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public CaseCategory Category { get; set; }
        public int? HeightCm { get; set; }
        public string? Build { get; set; }
        public string? HairColour { get; set; }
        public string? EyeColour { get; set; }
        public string? DistinguishingMarks { get; set; }
        public string? ClothingLastSeen { get; set; }
        public string? MedicalConditions { get; set; }
        public DateTime LastSeenAt { get; set; }
        public string Province { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string LastSeenPlace { get; set; } = string.Empty;
        public string? Circumstances { get; set; }
        public string? PoliceCaseNumber { get; set; }
        public string? PoliceStation { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string? ContactEmail { get; set; }
        public bool ShowContactPublicly { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<CasePhotoDto> Photos { get; set; } = [];
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
