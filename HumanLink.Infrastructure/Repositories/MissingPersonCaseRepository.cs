namespace HumanLink.Infrastructure.Repositories
{
    public class MissingPersonCaseRepository(ApplicationDbContext context) : GenericRepository<MissingPersonCase>(context), IMissingPersonCaseRepository
    {
        public async Task<MissingPersonCase?> GetByIdWithPhotosAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Photos)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<MissingPersonCase?> GetByCaseNumberAsync(string caseNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Photos)
                .FirstOrDefaultAsync(c => c.CaseNumber == caseNumber, cancellationToken);
        }
    }
}
