namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/my-cases")]
    [Authorize]
    public class MyCasesController(IMyCaseService myCaseService, ICurrentUserService currentUser) : ControllerBase
    {
        /// <summary>
        /// Create
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveCaseDto dto, CancellationToken cancellationToken)
        {
            var created = await myCaseService.CreateAsync(currentUser.GetRequiredUserId(), dto, cancellationToken);

            return CreatedAtAction(nameof(GetMyCase), new { id = created.Id },
                ApiResponse<CaseDetailsDto>.SuccessResponse(created, "Case submitted. It will be visible to the public once a moderator approves it."));
        }

        /// <summary>
        /// GetMyCases
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetMyCases([FromQuery] MyCasesQueryParams query, CancellationToken cancellationToken)
        {
            var result = await myCaseService.GetMyCasesAsync(currentUser.GetRequiredUserId(), query, cancellationToken);

            return Ok(ApiResponse<PagedResult<MyCaseListItemDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// GetMyCase
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetMyCase(Guid id, CancellationToken cancellationToken)
        {
            var result = await myCaseService.GetMyCaseAsync(currentUser.GetRequiredUserId(), id, cancellationToken);

            return Ok(ApiResponse<CaseDetailsDto>.SuccessResponse(result));
        }

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] SaveCaseDto dto, CancellationToken cancellationToken)
        {
            var result = await myCaseService.UpdateAsync(currentUser.GetRequiredUserId(), id, dto, cancellationToken);

            return Ok(ApiResponse<CaseDetailsDto>.SuccessResponse(result, "Case updated."));
        }


        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await myCaseService.DeleteAsync(currentUser.GetRequiredUserId(), id, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Case deleted."));
        }
    }
}
