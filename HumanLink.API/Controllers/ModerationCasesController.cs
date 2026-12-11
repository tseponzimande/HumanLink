using HumanLink.Application.DTOs.Cases;
using HumanLink.Application.DTOs.Common;
using HumanLink.Application.DTOs.Moderation;
using HumanLink.Application.Interfaces;
using HumanLink.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/moderation/cases")]
    [Authorize(Roles = Roles.AdminOrModerator)]
    public class ModerationCasesController(
        ICaseModerationService moderationService,
        ICaseLifecycleService lifecycleService,
        ICaseTimelineService timelineService,
        ICurrentUserService currentUser) : ControllerBase
    {

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
        {
            var summary = await moderationService.GetSummaryAsync(cancellationToken);

            return Ok(ApiResponse<ModerationSummaryDto>.SuccessResponse(summary));
        }

        [HttpGet]
        public async Task<IActionResult> GetCases([FromQuery] ModerationCaseQueryParams query, CancellationToken cancellationToken)
        {
            var result = await moderationService.GetCasesAsync(query, cancellationToken);

            return Ok(ApiResponse<PagedResult<ModerationCaseListItemDto>>.SuccessResponse(result));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCase(Guid id, CancellationToken cancellationToken)
        {
            var result = await moderationService.GetCaseAsync(id, cancellationToken);

            return Ok(ApiResponse<ModerationCaseDetailsDto>.SuccessResponse(result));
        }

        [HttpPost("{id:guid}/approve")]
        public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
        {
            var result = await moderationService.ApproveAsync(currentUser.GetRequiredUserId(), id, cancellationToken);

            return Ok(ApiResponse<ModerationCaseDetailsDto>.SuccessResponse(result, "Case approved. It is now public."));
        }

        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] RejectCaseDto dto, CancellationToken cancellationToken)
        {
            var result = await moderationService.RejectAsync(currentUser.GetRequiredUserId(), id, dto, cancellationToken);

            return Ok(ApiResponse<ModerationCaseDetailsDto>.SuccessResponse(result, "Case rejected. The owner has been told why."));
        }


        [HttpPost("{id:guid}/status")]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeCaseStatusDto dto, CancellationToken cancellationToken)
        {
            var result = await lifecycleService.ChangeStatusAsModeratorAsync(id, dto, cancellationToken);

            return Ok(ApiResponse<CaseDetailsDto>.SuccessResponse(result, "Case status updated."));
        }

        [HttpGet("{id:guid}/timeline")]
        public async Task<IActionResult> GetTimeline(Guid id, CancellationToken cancellationToken)
        {
            var result = await timelineService.GetModerationTimelineAsync(id, cancellationToken);

            return Ok(ApiResponse<List<CaseTimelineItemDto>>.SuccessResponse(result));
        }
    }
}



//namespace HumanLink.API.Controllers
//{
//    [ApiController]
//    [Route("api/moderation/cases")]
//    [Authorize(Roles = Roles.AdminOrModerator)]
//    public class ModerationCasesController(ICaseModerationService moderationService, ICurrentUserService currentUser) : ControllerBase
//    {
//        /// <summary>
//        /// GetSummary
//        /// </summary>
//        /// <param name="cancellationToken"></param>
//        /// <returns></returns>
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [HttpGet("summary")]
//        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
//        {
//            var summary = await moderationService.GetSummaryAsync(cancellationToken);

//            return Ok(ApiResponse<ModerationSummaryDto>.SuccessResponse(summary));
//        }

//        /// <summary>
//        /// GetCases
//        /// </summary>
//        /// <param name="query"></param>
//        /// <param name="cancellationToken"></param>
//        /// <returns></returns>
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [HttpGet]
//        public async Task<IActionResult> GetCases([FromQuery] ModerationCaseQueryParams query, CancellationToken cancellationToken)
//        {
//            var result = await moderationService.GetCasesAsync(query, cancellationToken);

//            return Ok(ApiResponse<PagedResult<ModerationCaseListItemDto>>.SuccessResponse(result));
//        }

//        /// <summary>
//        /// GetCase
//        /// </summary>
//        /// <param name="id"></param>
//        /// <param name="cancellationToken"></param>
//        /// <returns></returns>
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [HttpGet("{id:guid}")]
//        public async Task<IActionResult> GetCase(Guid id, CancellationToken cancellationToken)
//        {
//            var result = await moderationService.GetCaseAsync(id, cancellationToken);

//            return Ok(ApiResponse<ModerationCaseDetailsDto>.SuccessResponse(result));
//        }


//        /// <summary>
//        /// Approve
//        /// </summary>
//        /// <param name="id"></param>
//        /// <param name="cancellationToken"></param>
//        /// <returns></returns>
//        [HttpPost("{id:guid}/approve")]
//        public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
//        {
//            var result = await moderationService.ApproveAsync(currentUser.GetRequiredUserId(), id, cancellationToken);

//            return Ok(ApiResponse<ModerationCaseDetailsDto>.SuccessResponse(result, "Case approved. It is now public."));
//        }

//        /// <summary>
//        /// Reject
//        /// </summary>
//        /// <param name="id"></param>
//        /// <param name="dto"></param>
//        /// <param name="cancellationToken"></param>
//        /// <returns></returns>
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [HttpPost("{id:guid}/reject")]
//        public async Task<IActionResult> Reject(Guid id, [FromBody] RejectCaseDto dto, CancellationToken cancellationToken)
//        {
//            var result = await moderationService.RejectAsync(currentUser.GetRequiredUserId(), id, dto, cancellationToken);

//            return Ok(ApiResponse<ModerationCaseDetailsDto>.SuccessResponse(result, "Case rejected. The owner has been told why."));
//        }
//    }
//}