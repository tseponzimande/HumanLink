namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/my-cases/{caseId:guid}/photos")]
    [Authorize]
    public class MyCasePhotosController(ICasePhotoService photoService, ICurrentUserService currentUser) : ControllerBase
    {

        /// <summary>
        /// Upload
        /// </summary>
        /// <param name="caseId"></param>
        /// <param name="file"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestException"></exception>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(FileRules.MaxCasePhotoRequestBytes)]
        public async Task<IActionResult> Upload(Guid caseId, IFormFile? file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("Please select an image to upload.");

            await using var stream = file.OpenReadStream();
            var photos = await photoService.AddPhotoAsync(currentUser.GetRequiredUserId(), caseId, stream, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, ApiResponse<List<CasePhotoDto>>.SuccessResponse(photos, "Photo added."));
        }


        /// <summary>
        /// SetMain
        /// </summary>
        /// <param name="caseId"></param>
        /// <param name="photoId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{photoId:guid}/main")]
        public async Task<IActionResult> SetMain(Guid caseId, Guid photoId, CancellationToken cancellationToken)
        {
            var photos = await photoService.SetMainPhotoAsync(currentUser.GetRequiredUserId(), caseId, photoId, cancellationToken);

            return Ok(ApiResponse<List<CasePhotoDto>>.SuccessResponse(photos, "Main photo updated."));
        }

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="caseId"></param>
        /// <param name="photoId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{photoId:guid}")]
        public async Task<IActionResult> Delete(Guid caseId, Guid photoId, CancellationToken cancellationToken)
        {
            var photos = await photoService.DeletePhotoAsync(currentUser.GetRequiredUserId(), caseId, photoId, cancellationToken);

            return Ok(ApiResponse<List<CasePhotoDto>>.SuccessResponse(photos, "Photo deleted."));
        }
    }
}
