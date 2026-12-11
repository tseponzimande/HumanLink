namespace HumanLink.Application.DTOs.Cases
{
    public class ChangeCaseStatusDto
    {
        [Required(ErrorMessage = "Status is required.")]
        [EnumDataType(typeof(CaseStatus), ErrorMessage = "Status is not valid.")]
        public CaseStatus? Status { get; set; }

        [StringLength(1000)]
        public string? Note { get; set; }
    }
}
