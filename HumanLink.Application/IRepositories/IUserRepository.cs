namespace HumanLink.Application.IRepositories
{
    public interface IUserRepository
    {
        Task<PagedResult<User>> GetPagedAsync(UserQueryParams query, CancellationToken cancellationToken = default);
        Task<Dictionary<Guid, List<string>>> GetRolesForUsersAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default);
        Task<int> CountActiveUsersInRoleAsync(string roleName, CancellationToken cancellationToken = default);
    }
}
