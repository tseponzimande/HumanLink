namespace HumanLink.Application.DTOs.Cases
{
    public class CaseTimelineItemDto
    {
        public Guid Id { get; set; }
        public DateTime OccurredAt { get; set; }
        public CaseStatus? FromStatus { get; set; }
        public CaseStatus ToStatus { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string? ChangedByName { get; set; }
    }
}
