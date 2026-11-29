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

        public async Task<PagedResult<MissingPersonCase>> GetByOwnerPagedAsync(Guid ownerId, MyCasesQueryParams query, CancellationToken cancellationToken = default)
        {
            IQueryable<MissingPersonCase> cases = _dbSet
                .AsNoTracking()
                .Include(c => c.Photos)
                .Where(c => c.OwnerId == ownerId);

            if (query.Status.HasValue)
            {
                var status = query.Status.Value;
                cases = cases.Where(c => c.Status == status);
            }

            var totalCount = await cases.CountAsync(cancellationToken);

            var items = await cases
                .OrderByDescending(c => c.CreatedAt)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<MissingPersonCase>
            {
                Items = items,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
