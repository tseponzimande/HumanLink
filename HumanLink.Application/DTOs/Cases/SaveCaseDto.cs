namespace HumanLink.Application.DTOs.Cases
{
    public class SaveCaseDto
    {
        #region Person

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Nickname { get; set; }

        [Required(ErrorMessage = "Age when missing is required.")]
        [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
        public int? AgeWhenMissing { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender is not valid.")]
        public Gender? Gender { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [EnumDataType(typeof(CaseCategory), ErrorMessage = "Category is not valid.")]
        public CaseCategory? Category { get; set; }

        #endregion

        #region Description

        [Range(30, 260, ErrorMessage = "Height must be between 30 and 260 cm.")]
        public int? HeightCm { get; set; }

        [StringLength(50)]
        public string? Build { get; set; }

        [StringLength(50)]
        public string? HairColour { get; set; }

        [StringLength(50)]
        public string? EyeColour { get; set; }

        [StringLength(1000)]
        public string? DistinguishingMarks { get; set; }

        [StringLength(1000)]
        public string? ClothingLastSeen { get; set; }

        [StringLength(1000)]
        public string? MedicalConditions { get; set; }

        #endregion

        #region Last seen

        [Required(ErrorMessage = "Date last seen is required.")]
        public DateTime? LastSeenAt { get; set; }

        [Required(ErrorMessage = "Province is required.")]
        [StringLength(100)]
        public string Province { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Place last seen is required.")]
        [StringLength(500)]
        public string LastSeenPlace { get; set; } = string.Empty;

        [StringLength(4000)]
        public string? Circumstances { get; set; }

        #endregion

        #region Police

        [StringLength(50)]
        public string? PoliceCaseNumber { get; set; }

        [StringLength(150)]
        public string? PoliceStation { get; set; }

        #endregion

        #region Contact

        [Required(ErrorMessage = "Contact name is required.")]
        [StringLength(150)]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact phone is required.")]
        [Phone(ErrorMessage = "Contact phone is not valid.")]
        [StringLength(30)]
        public string ContactPhone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Contact email is not valid.")]
        [StringLength(256)]
        public string? ContactEmail { get; set; }

        public bool ShowContactPublicly { get; set; }

        #endregion
    }
}
