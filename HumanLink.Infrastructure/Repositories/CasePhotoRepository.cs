namespace HumanLink.Infrastructure.Repositories
{
    public class CasePhotoRepository(ApplicationDbContext context) : GenericRepository<CasePhoto>(context), ICasePhotoRepository
    {
        public async Task<int> CountByCaseAsync(Guid caseId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.CountAsync(p => p.MissingPersonCaseId == caseId, cancellationToken);
        }
    }
}
