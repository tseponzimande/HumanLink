namespace HumanLink.Application.DTOs.Moderation
{
    public class ModerationSummaryDto
    {
        public int PendingCount { get; set; }
        public int ActiveCount { get; set; }
        public int RejectedCount { get; set; }
    }
}
