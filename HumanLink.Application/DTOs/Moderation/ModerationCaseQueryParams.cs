namespace HumanLink.Application.DTOs.Moderation
{
    public class ModerationCaseQueryParams : PaginationParams
    {
        public CaseStatus? Status { get; set; }

        [StringLength(100)]
        public string? Search { get; set; }
    }
}
