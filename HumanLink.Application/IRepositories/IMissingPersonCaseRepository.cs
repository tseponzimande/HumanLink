namespace HumanLink.Application.IRepositories
{
    public interface IMissingPersonCaseRepository : IGenericRepository<MissingPersonCase>
    {
        Task<MissingPersonCase?> GetByIdWithPhotosAsync(Guid id, CancellationToken cancellationToken = default);
        Task<MissingPersonCase?> GetByCaseNumberAsync(string caseNumber, CancellationToken cancellationToken = default);
    }
}
