namespace HumanLink.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController(IProfileService profileService, ICurrentUserService currentUser) : ControllerBase
    {
        /// <summary>
        /// GetMyProfile
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
        {
            var profile = await profileService.GetMyProfileAsync(currentUser.GetRequiredUserId(), cancellationToken);

            return Ok(ApiResponse<ProfileDto>.SuccessResponse(profile));
        }

        /// <summary>
        /// UpdateMyProfile
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileDto dto, CancellationToken cancellationToken)
        {
            var profile = await profileService.UpdateMyProfileAsync(currentUser.GetRequiredUserId(), dto, cancellationToken);

            return Ok(ApiResponse<ProfileDto>.SuccessResponse(profile, "Profile updated."));
        }

        /// <summary>
        /// UploadPicture
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("picture")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPicture(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("Please select an image to upload.");

            await using var stream = file.OpenReadStream();
            var profile = await profileService.UploadProfilePictureAsync(currentUser.GetRequiredUserId(), stream, cancellationToken);

            return Ok(ApiResponse<ProfileDto>.SuccessResponse(profile, "Profile picture updated."));
        }

        /// <summary>
        /// DeletePicture
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("picture")]
        public async Task<IActionResult> DeletePicture(CancellationToken cancellationToken)
        {
            var profile = await profileService.DeleteProfilePictureAsync(currentUser.GetRequiredUserId(), cancellationToken);

            return Ok(ApiResponse<ProfileDto>.SuccessResponse(profile, "Profile picture removed."));
        }

        /// <summary>
        /// GetMyProfile
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("deactivate")]
        public async Task<IActionResult> Deactivate([FromBody] DeactivateAccountDto dto, CancellationToken cancellationToken)
        {
            await profileService.DeactivateAccountAsync(currentUser.GetRequiredUserId(), dto, cancellationToken);

            return Ok(ApiResponse<object>.MessageResponse("Your account has been deactivated."));
        }
    }
}
