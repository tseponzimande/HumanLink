namespace HumanLink.Application.IRepositories
{
    public interface ICasePhotoRepository : IGenericRepository<CasePhoto>
    {
        Task<int> CountByCaseAsync(Guid caseId, CancellationToken cancellationToken = default);
    }
}
