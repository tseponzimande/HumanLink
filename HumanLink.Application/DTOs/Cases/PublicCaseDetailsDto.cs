namespace HumanLink.Application.DTOs.Cases
{
    public class PublicCaseDetailsDto
    {
        public Guid Id { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public CaseStatus Status { get; set; }
        public bool IsFeatured { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Nickname { get; set; }
        public int AgeWhenMissing { get; set; }
        public Gender Gender { get; set; }
        public CaseCategory Category { get; set; }
        public bool IsMinor { get; set; }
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
        public bool ContactIsPublic { get; set; }
        public string? ContactName { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public int DaysMissing { get; set; }
        public DateTime? ClosedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CasePhotoDto> Photos { get; set; } = [];
    }
}
