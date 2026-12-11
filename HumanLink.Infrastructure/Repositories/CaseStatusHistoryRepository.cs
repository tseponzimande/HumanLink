namespace HumanLink.Infrastructure.Repositories
{
    public class CaseStatusHistoryRepository(ApplicationDbContext context)
        : GenericRepository<CaseStatusHistory>(context), ICaseStatusHistoryRepository
    {
        public async Task<List<CaseStatusHistory>> GetByCaseAsync(Guid caseId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(h => h.MissingPersonCaseId == caseId)
                .OrderBy(h => h.CreatedAt)
                .ThenBy(h => h.Id)
                .ToListAsync(cancellationToken);
        }
    }
}
