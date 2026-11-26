namespace HumanLink.Application.Interfaces
{
    public interface IAdminUserService
    {
        Task<PagedResult<AdminUserDto>> GetUsersAsync(UserQueryParams query, CancellationToken cancellationToken = default);
        Task<AdminUserDto> GetUserAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<AdminUserDto> UpdateRolesAsync(Guid actingUserId, Guid targetUserId, UpdateUserRolesDto dto, CancellationToken cancellationToken = default);
        Task<AdminUserDto> SetActiveStatusAsync(Guid actingUserId, Guid targetUserId, bool isActive, CancellationToken cancellationToken = default);
        Task<AdminUserDto> UnlockUserAsync(Guid targetUserId, CancellationToken cancellationToken = default);
    }
}