namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/my-cases/{caseId:guid}")]
    [Authorize]
    public class MyCaseLifecycleController(
        ICaseLifecycleService lifecycleService,
        ICaseTimelineService timelineService,
        ICurrentUserService currentUser) : ControllerBase
    {

        [HttpPost("status")]
        public async Task<IActionResult> ChangeStatus(Guid caseId, [FromBody] ChangeCaseStatusDto dto, CancellationToken cancellationToken)
        {
            var result = await lifecycleService.ChangeOwnerStatusAsync(currentUser.GetRequiredUserId(), caseId, dto, cancellationToken);

            return Ok(ApiResponse<CaseDetailsDto>.SuccessResponse(result, "Case status updated."));
        }

        [HttpGet("timeline")]
        public async Task<IActionResult> GetTimeline(Guid caseId, CancellationToken cancellationToken)
        {
            var result = await timelineService.GetOwnerTimelineAsync(currentUser.GetRequiredUserId(), caseId, cancellationToken);

            return Ok(ApiResponse<List<CaseTimelineItemDto>>.SuccessResponse(result));
        }
    }
}
