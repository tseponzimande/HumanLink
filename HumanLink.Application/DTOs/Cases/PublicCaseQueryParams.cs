namespace HumanLink.Application.DTOs.Cases
{
    public class PublicCaseQueryParams : PaginationParams
    {
        [StringLength(100)]
        public string? Search { get; set; }

        [StringLength(100)]
        public string? Province { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        public CaseCategory? Category { get; set; }
        public Gender? Gender { get; set; }

        [Range(0, 120)]
        public int? MinAge { get; set; }

        [Range(0, 120)]
        public int? MaxAge { get; set; }

        public DateTime? LastSeenFrom { get; set; }
        public DateTime? LastSeenTo { get; set; }

        public CaseSortBy SortBy { get; set; } = CaseSortBy.Newest;
    }
}
