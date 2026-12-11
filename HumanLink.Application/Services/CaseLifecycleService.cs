namespace HumanLink.Application.Services
{
    public class CaseLifecycleService(IUnitOfWork unitOfWork, IMapper mapper) : ICaseLifecycleService
    {
        #region Properties and fields

        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        #endregion

        public async Task<CaseDetailsDto> ChangeOwnerStatusAsync(Guid ownerId, Guid caseId, ChangeCaseStatusDto dto, CancellationToken cancellationToken = default)
        {
            var missingCase = await _unitOfWork.MissingPersonCase.GetByIdWithPhotosAsync(caseId, cancellationToken);

            if (missingCase == null || missingCase.OwnerId != ownerId)
                throw new NotFoundException(ErrorMessages.CaseNotFound);

            await ApplyAsync(missingCase, dto, cancellationToken);

            var details = _mapper.Map<CaseDetailsDto>(missingCase);
            details.CanEdit = CaseStatusRules.CanOwnerEdit(missingCase.Status);
            details.CanDelete = CaseStatusRules.CanOwnerDelete(missingCase.Status);
            return details;
        }

        public async Task<CaseDetailsDto> ChangeStatusAsModeratorAsync(Guid caseId, ChangeCaseStatusDto dto, CancellationToken cancellationToken = default)
        {
            var missingCase = await _unitOfWork.MissingPersonCase.GetByIdWithPhotosAsync(caseId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.CaseNotFound);

            await ApplyAsync(missingCase, dto, cancellationToken);

            var details = _mapper.Map<CaseDetailsDto>(missingCase);
            details.CanEdit = false;
            details.CanDelete = false;
            return details;
        }

        #region Helpers

        private async Task ApplyAsync(MissingPersonCase missingCase, ChangeCaseStatusDto dto, CancellationToken cancellationToken)
        {
            var from = missingCase.Status;
            var to = dto.Status!.Value;

            if (!CaseStatusRules.CanChangeLifecycleStatus(from, to))
                throw new BadRequestException($"A case cannot be changed from {from} to {to}.");

            var note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim();

            if (to == CaseStatus.Closed && (note == null || note.Length < 5))
                throw new BadRequestException(ErrorMessages.CloseNoteRequired);

            missingCase.Status = to;

            if (to == CaseStatus.Active)
            {
                missingCase.ClosedAt = null;
            }
            else
            {
                missingCase.ClosedAt = DateTime.UtcNow;
                missingCase.IsFeatured = false;
            }

            await _unitOfWork.CaseStatusHistory.AddAsync(CaseHistoryFactory.Create(missingCase.Id, from, to, note), cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
