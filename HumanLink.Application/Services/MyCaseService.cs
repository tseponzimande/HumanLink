namespace HumanLink.Application.Services
{
    public class MyCaseService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IFileStorageService fileStorage) : IMyCaseService
    {
        #region Properties and fields

        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IFileStorageService _fileStorage = fileStorage;

        #endregion

        #region Create

        public async Task<CaseDetailsDto> CreateAsync(Guid ownerId, SaveCaseDto dto, CancellationToken cancellationToken = default)
        {
            ValidateAndNormalize(dto);

            var pendingCount = await _unitOfWork.MissingPersonCase.CountAsync(
                c => c.OwnerId == ownerId && c.Status == CaseStatus.PendingReview, cancellationToken);

            if (pendingCount >= CaseRules.MaxPendingCasesPerUser)
                throw new BadRequestException(ErrorMessages.TooManyPendingCases);

            var missingCase = new MissingPersonCase
            {
                OwnerId = ownerId,
                Status = CaseStatus.PendingReview 
            };

            ApplyDto(dto, missingCase);

            await _unitOfWork.MissingPersonCase.AddAsync(missingCase, cancellationToken);

            await _unitOfWork.CaseStatusHistory.AddAsync(
                CaseHistoryFactory.Create(missingCase.Id, null, CaseStatus.PendingReview), cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return BuildDetails(missingCase);
        }

        #endregion

        #region Read

        public async Task<PagedResult<MyCaseListItemDto>> GetMyCasesAsync(Guid ownerId, MyCasesQueryParams query, CancellationToken cancellationToken = default)
        {
            var page = await _unitOfWork.MissingPersonCase.GetByOwnerPagedAsync(ownerId, query, cancellationToken);

            return new PagedResult<MyCaseListItemDto>
            {
                Items = _mapper.Map<List<MyCaseListItemDto>>(page.Items),
                PageNumber = page.PageNumber,
                PageSize = page.PageSize,
                TotalCount = page.TotalCount
            };
        }

        public async Task<CaseDetailsDto> GetMyCaseAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken = default)
        {
            var missingCase = await GetOwnedCaseAsync(ownerId, caseId, cancellationToken);
            return BuildDetails(missingCase);
        }

        #endregion

        #region Update

        public async Task<CaseDetailsDto> UpdateAsync(Guid ownerId, Guid caseId, SaveCaseDto dto, CancellationToken cancellationToken = default)
        {
            var missingCase = await GetOwnedCaseAsync(ownerId, caseId, cancellationToken);

            if (!CanEdit(missingCase.Status))
                throw new BadRequestException(ErrorMessages.CaseNotEditable);

            ValidateAndNormalize(dto);
            ApplyDto(dto, missingCase);

            if (missingCase.Status == CaseStatus.Rejected)
            {
                await _unitOfWork.CaseStatusHistory.AddAsync(
                    CaseHistoryFactory.Create(missingCase.Id, CaseStatus.Rejected, CaseStatus.PendingReview), cancellationToken);

                missingCase.Status = CaseStatus.PendingReview;
                missingCase.RejectionReason = null;
                missingCase.ReviewedById = null;
                missingCase.ReviewedAt = null;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return BuildDetails(missingCase);
        }

        #endregion

        #region Delete

        public async Task DeleteAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken = default)
        {
            var missingCase = await GetOwnedCaseAsync(ownerId, caseId, cancellationToken);

            if (!CanDelete(missingCase.Status))
                throw new BadRequestException(ErrorMessages.CaseNotDeletable);

            var photoUrls = missingCase.Photos.Select(p => p.PhotoUrl).ToList();

            _unitOfWork.MissingPersonCase.Remove(missingCase);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            foreach (var url in photoUrls)
                await _fileStorage.DeleteAsync(url, cancellationToken);
        }

        #endregion

        #region Helpers

        private static bool CanEdit(CaseStatus status) => CaseStatusRules.CanOwnerEdit(status);

        private static bool CanDelete(CaseStatus status) => CaseStatusRules.CanOwnerDelete(status);

        private async Task<MissingPersonCase> GetOwnedCaseAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken)
        {
            var missingCase = await _unitOfWork.MissingPersonCase.GetByIdWithPhotosAsync(caseId, cancellationToken);

            if (missingCase == null || missingCase.OwnerId != ownerId)
                throw new NotFoundException(ErrorMessages.CaseNotFound);

            return missingCase;
        }

        private CaseDetailsDto BuildDetails(MissingPersonCase missingCase)
        {
            var details = _mapper.Map<CaseDetailsDto>(missingCase);
            details.CanEdit = CanEdit(missingCase.Status);
            details.CanDelete = CanDelete(missingCase.Status);
            return details;
        }

        private void ApplyDto(SaveCaseDto dto, MissingPersonCase missingCase)
        {
            _mapper.Map(dto, missingCase);

            missingCase.Gender = dto.Gender!.Value;
            missingCase.Category = dto.Category!.Value;
            missingCase.AgeWhenMissing = dto.AgeWhenMissing!.Value;
            missingCase.LastSeenAt = dto.LastSeenAt!.Value;
        }

        private static void ValidateAndNormalize(SaveCaseDto dto)
        {
            dto.FirstName = dto.FirstName.Trim();
            dto.LastName = dto.LastName.Trim();
            dto.Province = dto.Province.Trim();
            dto.City = dto.City.Trim();
            dto.LastSeenPlace = dto.LastSeenPlace.Trim();
            dto.ContactName = dto.ContactName.Trim();
            dto.ContactPhone = dto.ContactPhone.Trim();
            dto.Nickname = NullIfEmpty(dto.Nickname);
            dto.Build = NullIfEmpty(dto.Build);
            dto.HairColour = NullIfEmpty(dto.HairColour);
            dto.EyeColour = NullIfEmpty(dto.EyeColour);
            dto.DistinguishingMarks = NullIfEmpty(dto.DistinguishingMarks);
            dto.ClothingLastSeen = NullIfEmpty(dto.ClothingLastSeen);
            dto.MedicalConditions = NullIfEmpty(dto.MedicalConditions);
            dto.Circumstances = NullIfEmpty(dto.Circumstances);
            dto.PoliceCaseNumber = NullIfEmpty(dto.PoliceCaseNumber);
            dto.PoliceStation = NullIfEmpty(dto.PoliceStation);
            dto.ContactEmail = NullIfEmpty(dto.ContactEmail);

            var lastSeen = dto.LastSeenAt!.Value;
            lastSeen = lastSeen.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(lastSeen, DateTimeKind.Utc) : lastSeen.ToUniversalTime();

            if (lastSeen > DateTime.UtcNow.AddMinutes(5))
                throw new BadRequestException(ErrorMessages.LastSeenInFuture);

            dto.LastSeenAt = lastSeen;

            if (dto.DateOfBirth.HasValue && dto.DateOfBirth.Value > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new BadRequestException(ErrorMessages.DateOfBirthInFuture);

            var age = dto.AgeWhenMissing!.Value;
            var category = dto.Category!.Value;

            if (category == CaseCategory.Child && age >= CaseRules.AdultAge)
                throw new BadRequestException(ErrorMessages.ChildCategoryAgeMismatch);

            if (category is CaseCategory.Adult or CaseCategory.Elderly && age < CaseRules.AdultAge)
                throw new BadRequestException(ErrorMessages.AdultCategoryAgeMismatch);
        }

        private static string? NullIfEmpty(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        #endregion
    }
}
