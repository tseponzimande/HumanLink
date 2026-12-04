namespace HumanLink.Application.Interfaces
{
    public interface IMyCaseService
    {
        Task<CaseDetailsDto> CreateAsync(Guid ownerId, SaveCaseDto dto, CancellationToken cancellationToken = default);
        Task<PagedResult<MyCaseListItemDto>> GetMyCasesAsync(Guid ownerId, MyCasesQueryParams query, CancellationToken cancellationToken = default);
        Task<CaseDetailsDto> GetMyCaseAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken = default);
        Task<CaseDetailsDto> UpdateAsync(Guid ownerId, Guid caseId, SaveCaseDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken = default);
    }
}
