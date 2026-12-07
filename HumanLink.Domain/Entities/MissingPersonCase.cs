namespace HumanLink.Domain.Entities
{
    public class MissingPersonCase : BaseEntity
    {
        #region Case identity
        public int CaseSequence { get; set; }
        public string CaseNumber { get; set; } = string.Empty;
        public Guid OwnerId { get; set; }
        public User Owner { get; set; } = null!;

        #endregion

        #region Person

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => FirstName + LastName;
        public string? Nickname { get; set; }
        public int AgeWhenMissing { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public CaseCategory Category { get; set; }
        public bool IsMinor => AgeWhenMissing < Constants.CaseRules.AdultAge;

        #endregion

        #region Description

        public int? HeightCm { get; set; }
        public string? Build { get; set; }
        public string? HairColour { get; set; }
        public string? EyeColour { get; set; }
        public string? DistinguishingMarks { get; set; }
        public string? ClothingLastSeen { get; set; }
        public string? MedicalConditions { get; set; }

        #endregion

        #region Last seen

        public DateTime LastSeenAt { get; set; }
        public string Province { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string LastSeenPlace { get; set; } = string.Empty;
        public string? Circumstances { get; set; }

        #endregion

        #region Police

        public string? PoliceCaseNumber { get; set; }
        public string? PoliceStation { get; set; }

        #endregion

        #region Contact

        public string ContactName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string? ContactEmail { get; set; }
        public bool ShowContactPublicly { get; set; }

        #endregion

        #region Status and review

        public CaseStatus Status { get; set; } = CaseStatus.PendingReview;
        public string? RejectionReason { get; set; }
        public Guid? ReviewedById { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public bool IsFeatured { get; set; }

        #endregion

        public ICollection<CasePhoto> Photos { get; set; } = [];
    }
}
