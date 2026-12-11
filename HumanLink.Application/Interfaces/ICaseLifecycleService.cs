namespace HumanLink.Application.Interfaces
{
    public interface ICaseLifecycleService
    {
        Task<CaseDetailsDto> ChangeOwnerStatusAsync(Guid ownerId, Guid caseId, ChangeCaseStatusDto dto, CancellationToken cancellationToken = default);
        Task<CaseDetailsDto> ChangeStatusAsModeratorAsync(Guid caseId, ChangeCaseStatusDto dto, CancellationToken cancellationToken = default);
    }
}
