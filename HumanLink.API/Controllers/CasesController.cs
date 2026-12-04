namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class CasesController(IPublicCaseService publicCaseService) : ControllerBase
    {
        /// <summary>
        /// GetCases
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [HttpGet]
        public async Task<IActionResult> GetCases([FromQuery] PublicCaseQueryParams query, CancellationToken cancellationToken)
        {
            var result = await publicCaseService.GetCasesAsync(query, cancellationToken);

            return Ok(ApiResponse<PagedResult<PublicCaseListItemDto>>.SuccessResponse(result));
        }

        /// <summary>
        /// GetCase
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCase(Guid id, CancellationToken cancellationToken)
        {
            var result = await publicCaseService.GetCaseAsync(id, cancellationToken);

            return Ok(ApiResponse<PublicCaseDetailsDto>.SuccessResponse(result));
        }

        /// <summary>
        /// GetCaseByNumber
        /// </summary>
        /// <param name="caseNumber"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [HttpGet("by-number/{caseNumber}")]
        public async Task<IActionResult> GetCaseByNumber(string caseNumber, CancellationToken cancellationToken)
        {
            var result = await publicCaseService.GetCaseByNumberAsync(caseNumber, cancellationToken);

            return Ok(ApiResponse<PublicCaseDetailsDto>.SuccessResponse(result));
        }
    }
}
