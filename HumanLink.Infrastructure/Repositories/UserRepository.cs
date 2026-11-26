namespace HumanLink.Infrastructure.Repositories
{
    public class UserRepository(ApplicationDbContext context) : IUserRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<PagedResult<User>> GetPagedAsync(UserQueryParams query, CancellationToken cancellationToken = default)
        {
            var users = _context.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                users = users.Where(u => u.FirstName.Contains(term) || u.LastName.Contains(term) || (u.Email != null && u.Email.Contains(term)));
            }

            if (query.IsActive.HasValue)
            {
                var isActive = query.IsActive.Value;
                users = users.Where(u => u.IsActive == isActive);
            }

            if (!string.IsNullOrWhiteSpace(query.Role))
            {
                var roleName = query.Role.Trim();

                var userIdsInRole =
                    from userRole in _context.UserRoles
                    join role in _context.Roles on userRole.RoleId equals role.Id
                    where role.Name == roleName
                    select userRole.UserId;

                users = users.Where(u => userIdsInRole.Contains(u.Id));
            }

            var totalCount = await users.CountAsync(cancellationToken);

            var items = await users
                .OrderByDescending(u => u.CreatedAt)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<User>
            {
                Items = items,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<Dictionary<Guid, List<string>>> GetRolesForUsersAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default)
        {
            var ids = userIds.ToList();

            var rows = await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                where ids.Contains(userRole.UserId)
                select new { userRole.UserId, RoleName = role.Name })
                .ToListAsync(cancellationToken);

            return rows
                .GroupBy(r => r.UserId)
                .ToDictionary(g => g.Key, g => g.Select(r => r.RoleName ?? string.Empty).ToList());
        }

        public async Task<int> CountActiveUsersInRoleAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await (
                from userRole in _context.UserRoles
                join role in _context.Roles on userRole.RoleId equals role.Id
                join user in _context.Users on userRole.UserId equals user.Id
                where role.Name == roleName && user.IsActive
                select userRole.UserId)
                .CountAsync(cancellationToken);
        }
    }
}
