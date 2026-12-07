namespace HumanLink.Infrastructure.Repositories
{
    public class MissingPersonCaseRepository(ApplicationDbContext context)
        : GenericRepository<MissingPersonCase>(context), IMissingPersonCaseRepository
    {
        private const int MaxSearchWords = 5;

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

        public async Task<PagedResult<MissingPersonCase>> GetPublicPagedAsync(PublicCaseQueryParams query, CancellationToken cancellationToken = default)
        {
            IQueryable<MissingPersonCase> cases = _dbSet
                .AsNoTracking()
                .Include(c => c.Photos)
                .Where(c => c.Status == CaseStatus.Active);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var words = query.Search
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(MaxSearchWords);

                foreach (var word in words)
                {
                    var term = word;
                    cases = cases.Where(c =>
                        c.FirstName.Contains(term) ||
                        c.LastName.Contains(term) ||
                        (c.Nickname != null && c.Nickname.Contains(term)) ||
                        c.CaseNumber.Contains(term) ||
                        c.City.Contains(term));
                }
            }

            if (!string.IsNullOrWhiteSpace(query.Province))
            {
                var province = query.Province.Trim();
                cases = cases.Where(c => c.Province == province);
            }

            if (!string.IsNullOrWhiteSpace(query.City))
            {
                var city = query.City.Trim();
                cases = cases.Where(c => c.City == city);
            }

            if (query.Category.HasValue)
            {
                var category = query.Category.Value;
                cases = cases.Where(c => c.Category == category);
            }

            if (query.Gender.HasValue)
            {
                var gender = query.Gender.Value;
                cases = cases.Where(c => c.Gender == gender);
            }

            if (query.MinAge.HasValue)
            {
                var minAge = query.MinAge.Value;
                cases = cases.Where(c => c.AgeWhenMissing >= minAge);
            }

            if (query.MaxAge.HasValue)
            {
                var maxAge = query.MaxAge.Value;
                cases = cases.Where(c => c.AgeWhenMissing <= maxAge);
            }

            if (query.LastSeenFrom.HasValue)
            {
                var from = query.LastSeenFrom.Value;
                cases = cases.Where(c => c.LastSeenAt >= from);
            }

            if (query.LastSeenTo.HasValue)
            {
                var to = query.LastSeenTo.Value;
                cases = cases.Where(c => c.LastSeenAt <= to);
            }

            var totalCount = await cases.CountAsync(cancellationToken);

            cases = query.SortBy switch
            {
                CaseSortBy.LastSeenRecent => cases.OrderByDescending(c => c.LastSeenAt).ThenBy(c => c.Id),
                CaseSortBy.LastSeenOldest => cases.OrderBy(c => c.LastSeenAt).ThenBy(c => c.Id),
                _ => cases.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id)
            };

            var items = await cases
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

        public async Task<PagedResult<MissingPersonCase>> GetModerationPagedAsync(ModerationCaseQueryParams query, CancellationToken cancellationToken = default)
        {
            var status = query.Status ?? CaseStatus.PendingReview;

            IQueryable<MissingPersonCase> cases = _dbSet
                .AsNoTracking()
                .Include(c => c.Photos)
                .Include(c => c.Owner)
                .Where(c => c.Status == status);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var words = query.Search
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(MaxSearchWords);

                foreach (var word in words)
                {
                    var term = word;
                    cases = cases.Where(c =>
                        c.FirstName.Contains(term) ||
                        c.LastName.Contains(term) ||
                        c.CaseNumber.Contains(term) ||
                        c.City.Contains(term) ||
                        (c.Owner.Email != null && c.Owner.Email.Contains(term)));
                }
            }

            var totalCount = await cases.CountAsync(cancellationToken);

            cases = status == CaseStatus.PendingReview
                ? cases.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
                : cases.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id);

            var items = await cases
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

        public async Task<MissingPersonCase?> GetForModerationAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Photos)
                .Include(c => c.Owner)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
    }
}
