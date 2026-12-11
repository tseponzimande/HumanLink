namespace HumanLink.Application.Interfaces
{
    public interface ICaseTimelineService
    {
        Task<List<CaseTimelineItemDto>> GetOwnerTimelineAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken = default);
        Task<List<CaseTimelineItemDto>> GetPublicTimelineAsync(Guid caseId, CancellationToken cancellationToken = default);
        Task<List<CaseTimelineItemDto>> GetModerationTimelineAsync(Guid caseId, CancellationToken cancellationToken = default);
    }
}
