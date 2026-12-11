namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/cases/{caseId:guid}/timeline")]
    [AllowAnonymous]
    public class CaseTimelineController(ICaseTimelineService timelineService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetTimeline(Guid caseId, CancellationToken cancellationToken)
        {
            var result = await timelineService.GetPublicTimelineAsync(caseId, cancellationToken);

            return Ok(ApiResponse<List<CaseTimelineItemDto>>.SuccessResponse(result));
        }
    }
}
