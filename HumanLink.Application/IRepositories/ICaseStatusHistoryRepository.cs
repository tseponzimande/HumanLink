namespace HumanLink.Application.IRepositories
{
    public interface ICaseStatusHistoryRepository : IGenericRepository<CaseStatusHistory>
    {
        Task<List<CaseStatusHistory>> GetByCaseAsync(Guid caseId, CancellationToken cancellationToken = default);
    }
}