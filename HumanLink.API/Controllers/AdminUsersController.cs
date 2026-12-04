namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = Roles.AdminOrModerator)]
    public class AdminUsersController(IAdminUserService adminUserService, ICurrentUserService currentUser) : ControllerBase
    {
        /// <summary>
        /// GetUsers
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] UserQueryParams query, CancellationToken cancellationToken)
        {
            var result = await adminUserService.GetUsersAsync(query, cancellationToken);

            return Ok(ApiResponse<PagedResult<AdminUserDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// GetUser
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUser(Guid id, CancellationToken cancellationToken)
        {
            var user = await adminUserService.GetUserAsync(id, cancellationToken);

            return Ok(ApiResponse<AdminUserDto>.SuccessResponse(user));
        }


        /// <summary>
        /// UpdateRoles
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id:guid}/roles")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> UpdateRoles(Guid id, [FromBody] UpdateUserRolesDto dto, CancellationToken cancellationToken)
        {
            var user = await adminUserService.UpdateRolesAsync(currentUser.GetRequiredUserId(), id, dto, cancellationToken);

            return Ok(ApiResponse<AdminUserDto>.SuccessResponse(user, "User roles updated."));
        }


        /// <summary>
        /// Activate
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("{id:guid}/activate")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
        {
            var user = await adminUserService.SetActiveStatusAsync(currentUser.GetRequiredUserId(), id, true, cancellationToken);

            return Ok(ApiResponse<AdminUserDto>.SuccessResponse(user, "User activated."));
        }


        /// <summary>
        /// Deactivate
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("{id:guid}/deactivate")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
        {
            var user = await adminUserService.SetActiveStatusAsync(currentUser.GetRequiredUserId(), id, false, cancellationToken);

            return Ok(ApiResponse<AdminUserDto>.SuccessResponse(user, "User deactivated."));
        }


        /// <summary>
        /// Unlock
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("{id:guid}/unlock")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Unlock(Guid id, CancellationToken cancellationToken)
        {
            var user = await adminUserService.UnlockUserAsync(id, cancellationToken);

            return Ok(ApiResponse<AdminUserDto>.SuccessResponse(user, "User unlocked."));
        }
    }
}
