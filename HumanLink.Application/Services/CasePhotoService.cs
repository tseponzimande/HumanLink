namespace HumanLink.Application.Services
{
    public class CasePhotoService(IUnitOfWork unitOfWork, IMapper mapper, IFileStorageService fileStorage, ILogger<CasePhotoService> logger) : ICasePhotoService
    {
        #region Properties and fields

        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IFileStorageService _fileStorage = fileStorage;
        private readonly ILogger<CasePhotoService> _logger = logger;

        #endregion

        #region Add

        public async Task<List<CasePhotoDto>> AddPhotoAsync(Guid ownerId, Guid caseId, Stream imageStream, CancellationToken cancellationToken = default)
        {
            try
            {
                var missingCase = await GetEditableCaseAsync(ownerId, caseId, cancellationToken);

                var photoCount = await _unitOfWork.CasePhoto.CountByCaseAsync(caseId, cancellationToken);
                if (photoCount >= CaseRules.MaxPhotosPerCase)
                    throw new BadRequestException(ErrorMessages.TooManyPhotos);

                if (imageStream.Length == 0 || imageStream.Length > FileRules.MaxCasePhotoSizeBytes)
                    throw new BadRequestException(ErrorMessages.InvalidCasePhoto);

                var extension = FileValidationHelper.GetImageExtension(imageStream) ?? throw new BadRequestException(ErrorMessages.InvalidCasePhoto);

                var photoUrl = await _fileStorage.SaveAsync(imageStream, extension, UploadFolders.CasePhotos, cancellationToken);

                var photo = new CasePhoto
                {
                    MissingPersonCaseId = missingCase.Id,
                    PhotoUrl = photoUrl,
                    IsMain = photoCount == 0
                };

                try
                {
                    await _unitOfWork.CasePhoto.AddAsync(photo, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                catch
                {
                    await _fileStorage.DeleteAsync(photoUrl, cancellationToken);
                    throw;
                }

                return BuildPhotoList(missingCase);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Occured : {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Set main

        public async Task<List<CasePhotoDto>> SetMainPhotoAsync(Guid ownerId, Guid caseId, Guid photoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var missingCase = await GetEditableCaseAsync(ownerId, caseId, cancellationToken);

                if (!missingCase.Photos.Any(p => p.Id == photoId))
                    throw new NotFoundException(ErrorMessages.PhotoNotFound);

                foreach (var photo in missingCase.Photos)
                    photo.IsMain = photo.Id == photoId;

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return BuildPhotoList(missingCase);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error Occured : {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Delete

        public async Task<List<CasePhotoDto>> DeletePhotoAsync(Guid ownerId, Guid caseId, Guid photoId, CancellationToken cancellationToken = default)
        {
            try
            {
                var missingCase = await GetEditableCaseAsync(ownerId, caseId, cancellationToken);

                var photo = missingCase.Photos.FirstOrDefault(p => p.Id == photoId) ?? throw new NotFoundException(ErrorMessages.PhotoNotFound);

                var photoUrl = photo.PhotoUrl;
                var wasMain = photo.IsMain;

                _unitOfWork.CasePhoto.Remove(photo);

                if (wasMain)
                {
                    var nextMain = missingCase.Photos
                        .Where(p => p.Id != photoId)
                        .OrderBy(p => p.CreatedAt)
                        .FirstOrDefault();

                    if (nextMain != null)
                        nextMain.IsMain = true;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _fileStorage.DeleteAsync(photoUrl, cancellationToken);

                return BuildPhotoList(missingCase);
            }
            catch(Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Helpers

        private async Task<MissingPersonCase> GetEditableCaseAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken)
        {
            try
            {
                var missingCase = await _unitOfWork.MissingPersonCase.GetByIdWithPhotosAsync(caseId, cancellationToken);

                if (missingCase == null || missingCase.OwnerId != ownerId)
                    throw new NotFoundException(ErrorMessages.CaseNotFound);

                if (!CaseStatusRules.CanOwnerEdit(missingCase.Status))
                    throw new BadRequestException(ErrorMessages.CaseNotEditable);

                return missingCase;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
                throw;
            }
        }

        private List<CasePhotoDto> BuildPhotoList(MissingPersonCase missingCase)
        {
            try
            {
                var photos = missingCase.Photos
                    .Where(p => !p.IsDeleted)
                    .OrderByDescending(p => p.IsMain)
                    .ThenBy(p => p.CreatedAt);

                return _mapper.Map<List<CasePhotoDto>>(photos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
                throw;
            }
        }

        #endregion
    }
}
