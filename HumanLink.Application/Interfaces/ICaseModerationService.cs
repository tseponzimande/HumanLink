namespace HumanLink.Application.Interfaces
{
    public interface ICaseModerationService
    {
        Task<ModerationSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
        Task<PagedResult<ModerationCaseListItemDto>> GetCasesAsync(ModerationCaseQueryParams query, CancellationToken cancellationToken = default);
        Task<ModerationCaseDetailsDto> GetCaseAsync(Guid caseId, CancellationToken cancellationToken = default);
        Task<ModerationCaseDetailsDto> ApproveAsync(Guid moderatorId, Guid caseId, CancellationToken cancellationToken = default);
        Task<ModerationCaseDetailsDto> RejectAsync(Guid moderatorId, Guid caseId, RejectCaseDto dto, CancellationToken cancellationToken = default);
    }
}
