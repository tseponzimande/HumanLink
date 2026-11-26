namespace HumanLink.Application.Services
{
    public class AdminUserService(UserManager<User> userManager, IUnitOfWork unitOfWork,
        IMapper mapper, ILogger<AdminUserService> logger) : IAdminUserService
    {
        #region Properties and fields

        private readonly UserManager<User> _userManager = userManager;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<AdminUserService> _logger = logger;

        #endregion

        #region Methods

        public async Task<PagedResult<AdminUserDto>> GetUsersAsync(UserQueryParams query, CancellationToken cancellationToken = default)
        {
            try
            {
                var page = await _unitOfWork.User.GetPagedAsync(query, cancellationToken);
                var users = page.Items.ToList();

                var rolesByUser = await _unitOfWork.User.GetRolesForUsersAsync(users.Select(u => u.Id), cancellationToken);

                var items = new List<AdminUserDto>();
                foreach (var user in users)
                {
                    var dto = _mapper.Map<AdminUserDto>(user);
                    dto.Roles = rolesByUser.TryGetValue(user.Id, out var roles) ? roles : new List<string>();
                    items.Add(dto);
                }

                return new PagedResult<AdminUserDto>
                {
                    Items = items,
                    PageNumber = page.PageNumber,
                    PageSize = page.PageSize,
                    TotalCount = page.TotalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        public async Task<AdminUserDto> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserEntityAsync(userId);
                return await BuildDtoAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }


        public async Task<AdminUserDto> UpdateRolesAsync(Guid actingUserId, Guid targetUserId, UpdateUserRolesDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserEntityAsync(targetUserId);

                var wantedRoles = new List<string> { Roles.User };

                foreach (var requested in dto.Roles.Select(r => r.Trim()).Where(r => r.Length > 0))
                {
                    var knownRole = Roles.All.FirstOrDefault(r => r.Equals(requested, StringComparison.OrdinalIgnoreCase)) ?? throw new BadRequestException(ErrorMessages.InvalidRole);

                    if (!wantedRoles.Contains(knownRole))
                        wantedRoles.Add(knownRole);
                }

                var currentRoles = await _userManager.GetRolesAsync(user);
                var rolesToAdd = wantedRoles.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();
                var rolesToRemove = currentRoles.Except(wantedRoles, StringComparer.OrdinalIgnoreCase).ToList();

                if (rolesToRemove.Contains(Roles.Admin))
                {
                    if (targetUserId == actingUserId)
                        throw new BadRequestException(ErrorMessages.CannotRemoveOwnAdminRole);

                    await EnsureNotLastActiveAdminAsync(user, cancellationToken);
                }

                if (rolesToAdd.Count > 0)
                    EnsureSucceeded(await _userManager.AddToRolesAsync(user, rolesToAdd));

                if (rolesToRemove.Count > 0)
                    EnsureSucceeded(await _userManager.RemoveFromRolesAsync(user, rolesToRemove));

                return await BuildDtoAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }


        public async Task<AdminUserDto> SetActiveStatusAsync(Guid actingUserId, Guid targetUserId, bool isActive, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserEntityAsync(targetUserId);

                if (user.IsActive == isActive)
                    return await BuildDtoAsync(user);

                if (!isActive)
                {
                    if (targetUserId == actingUserId)
                        throw new BadRequestException(ErrorMessages.CannotDeactivateSelf);

                    if (await _userManager.IsInRoleAsync(user, Roles.Admin))
                        await EnsureNotLastActiveAdminAsync(user, cancellationToken);
                }

                user.IsActive = isActive;
                EnsureSucceeded(await _userManager.UpdateAsync(user));

                if (!isActive)
                {
                    await _unitOfWork.Token.RevokeAllForUserAsync(user.Id, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }

                return await BuildDtoAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        public async Task<AdminUserDto> UnlockUserAsync(Guid targetUserId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserEntityAsync(targetUserId);

                EnsureSucceeded(await _userManager.SetLockoutEndDateAsync(user, null));
                EnsureSucceeded(await _userManager.ResetAccessFailedCountAsync(user));

                return await BuildDtoAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        private async Task<User> GetUserEntityAsync(Guid userId)
        {
            try
            {
                return await _userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException(ErrorMessages.UserNotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        private async Task<AdminUserDto> BuildDtoAsync(User user)
        {
            try
            {
                var dto = _mapper.Map<AdminUserDto>(user);
                dto.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        private async Task EnsureNotLastActiveAdminAsync(User user, CancellationToken cancellationToken)
        {
            try
            {
                if (!user.IsActive)
                    return;

                var activeAdmins = await _unitOfWork.User.CountActiveUsersInRoleAsync(Roles.Admin, cancellationToken);

                if (activeAdmins <= 1)
                    throw new BadRequestException(ErrorMessages.LastAdmin);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        private static void EnsureSucceeded(IdentityResult result)
        {
            if (!result.Succeeded)
                throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        #endregion
    }
}
