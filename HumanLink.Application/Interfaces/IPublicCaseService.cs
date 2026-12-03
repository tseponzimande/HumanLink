namespace HumanLink.Application.Interfaces
{
    public interface IPublicCaseService
    {
        Task<PagedResult<PublicCaseListItemDto>> GetCasesAsync(PublicCaseQueryParams query, CancellationToken cancellationToken = default);
        Task<PublicCaseDetailsDto> GetCaseAsync(Guid caseId, CancellationToken cancellationToken = default);
        Task<PublicCaseDetailsDto> GetCaseByNumberAsync(string caseNumber, CancellationToken cancellationToken = default);
    }
}
