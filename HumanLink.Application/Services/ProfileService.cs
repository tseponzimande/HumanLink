namespace HumanLink.Application.Services
{
    public class ProfileService(UserManager<User> userManager, IMapper mapper, IFileStorageService fileStorage,
        IUnitOfWork unitOfWork, ILogger<ProfileService> logger) : IProfileService
    {
        #region Properties and fields

        private readonly UserManager<User> _userManager = userManager;
        private readonly IMapper _mapper = mapper;
        private readonly IFileStorageService _fileStorage = fileStorage;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<ProfileService> _logger = logger;

        #endregion	

        #region Profile

        public async Task<ProfileDto> GetMyProfileAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await GetUserAsync(userId);
            return await BuildProfileAsync(user);
        }

        public async Task<ProfileDto> UpdateMyProfileAsync(Guid userId, UpdateProfileDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync(userId);

                dto.FirstName = dto.FirstName.Trim();

                dto.LastName = dto.LastName.Trim();

                dto.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();

                dto.Province = string.IsNullOrWhiteSpace(dto.Province) ? null : dto.Province.Trim();

                dto.City = string.IsNullOrWhiteSpace(dto.City) ? null : dto.City.Trim();

                _mapper.Map(dto, user);
                await SaveUserAsync(user);

                return await BuildProfileAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        #endregion

        #region Profile picture

        public async Task<ProfileDto> UploadProfilePictureAsync(Guid userId, Stream imageStream, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync(userId);

                if (imageStream.Length == 0 || imageStream.Length > FileRules.MaxImageSizeBytes)
                    throw new BadRequestException(ErrorMessages.InvalidImage);

                var extension = FileValidationHelper.GetImageExtension(imageStream)
                    ?? throw new BadRequestException(ErrorMessages.InvalidImage);

                var oldPictureUrl = user.ProfilePictureUrl;

                var newPictureUrl = await _fileStorage.SaveAsync(imageStream, extension, UploadFolders.Avatars, cancellationToken);

                user.ProfilePictureUrl = newPictureUrl;

                try
                {
                    await SaveUserAsync(user);
                }
                catch
                {
                    await _fileStorage.DeleteAsync(newPictureUrl, cancellationToken);
                    throw;
                }

                if (!string.IsNullOrEmpty(oldPictureUrl))
                    await _fileStorage.DeleteAsync(oldPictureUrl, cancellationToken);

                return await BuildProfileAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        public async Task<ProfileDto> DeleteProfilePictureAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync(userId);

                var oldPictureUrl = user.ProfilePictureUrl;

                if (!string.IsNullOrEmpty(oldPictureUrl))
                {
                    user.ProfilePictureUrl = null;

                    await SaveUserAsync(user);

                    await _fileStorage.DeleteAsync(oldPictureUrl, cancellationToken);
                }

                return await BuildProfileAsync(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        #endregion

        #region Deactivate

        public async Task DeactivateAccountAsync(Guid userId, DeactivateAccountDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync(userId);

                if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                    throw new BadRequestException(ErrorMessages.IncorrectPassword);

                user.IsActive = false;

                await SaveUserAsync(user);

                await _unitOfWork.Token.RevokeAllForUserAsync(user.Id, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        #endregion

        #region Helpers

        private async Task<User> GetUserAsync(Guid userId)
        {
            try
            {
                return await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException(ErrorMessages.UserNotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        private async Task SaveUserAsync(User user)
        {
            try
            {
                var result = await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                    throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        private async Task<ProfileDto> BuildProfileAsync(User user)
        {
            try
            {
                var profile = _mapper.Map<ProfileDto>(user);

                profile.Roles = (await _userManager.GetRolesAsync(user)).ToList();

                return profile;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        #endregion
    }
}
