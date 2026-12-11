namespace HumanLink.Application.Services
{
    public class CaseModerationService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        UserManager<User> userManager,
        IEmailService emailService,
        IOptions<AppSettings> appSettings,
        ILogger<CaseModerationService> logger) : ICaseModerationService
    {
        #region Properties and fields

        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly UserManager<User> _userManager = userManager;
        private readonly IEmailService _emailService = emailService;
        private readonly AppSettings _appSettings = appSettings.Value;
        private readonly ILogger<CaseModerationService> _logger = logger;

        #endregion

        #region Read

        public async Task<ModerationSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            var pending = await _unitOfWork.MissingPersonCase.CountAsync(c => c.Status == CaseStatus.PendingReview, cancellationToken);
            var active = await _unitOfWork.MissingPersonCase.CountAsync(c => c.Status == CaseStatus.Active, cancellationToken);
            var rejected = await _unitOfWork.MissingPersonCase.CountAsync(c => c.Status == CaseStatus.Rejected, cancellationToken);

            return new ModerationSummaryDto
            {
                PendingCount = pending,
                ActiveCount = active,
                RejectedCount = rejected
            };
        }

        public async Task<PagedResult<ModerationCaseListItemDto>> GetCasesAsync(ModerationCaseQueryParams query, CancellationToken cancellationToken = default)
        {
            query.Status ??= CaseStatus.PendingReview;

            var page = await _unitOfWork.MissingPersonCase.GetModerationPagedAsync(query, cancellationToken);

            return new PagedResult<ModerationCaseListItemDto>
            {
                Items = _mapper.Map<List<ModerationCaseListItemDto>>(page.Items),
                PageNumber = page.PageNumber,
                PageSize = page.PageSize,
                TotalCount = page.TotalCount
            };
        }

        public async Task<ModerationCaseDetailsDto> GetCaseAsync(Guid caseId, CancellationToken cancellationToken = default)
        {
            var missingCase = await LoadCaseAsync(caseId, cancellationToken);
            return await BuildDetailsAsync(missingCase, cancellationToken);
        }

        #endregion

        #region Approve

        public async Task<ModerationCaseDetailsDto> ApproveAsync(Guid moderatorId, Guid caseId, CancellationToken cancellationToken = default)
        {
            var missingCase = await LoadCaseForReviewAsync(moderatorId, caseId, cancellationToken);

            if (!CaseStatusRules.CanApprove(missingCase.Status))
                throw new BadRequestException(ErrorMessages.CaseNotPendingReview);

            if (missingCase.Photos.Count == 0)
                throw new BadRequestException(ErrorMessages.CaseNeedsPhoto);

            await _unitOfWork.CaseStatusHistory.AddAsync(
                CaseHistoryFactory.Create(missingCase.Id, missingCase.Status, CaseStatus.Active), cancellationToken);

            missingCase.Status = CaseStatus.Active;
            missingCase.RejectionReason = null;
            missingCase.ReviewedById = moderatorId;
            missingCase.ReviewedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await TrySendAsync(missingCase.Owner.Email, $"Your case {missingCase.CaseNumber} is now public", EmailTemplates.CaseApproved(
                    missingCase.Owner.FirstName, missingCase.CaseNumber, PersonName(missingCase), $"{FrontendUrl}/cases/{missingCase.Id}"),
                cancellationToken);

            return await BuildDetailsAsync(missingCase, cancellationToken);
        }

        #endregion

        #region Reject

        public async Task<ModerationCaseDetailsDto> RejectAsync(Guid moderatorId, Guid caseId, RejectCaseDto dto, CancellationToken cancellationToken = default)
        {
            var missingCase = await LoadCaseForReviewAsync(moderatorId, caseId, cancellationToken);

            if (!CaseStatusRules.CanReject(missingCase.Status))
                throw new BadRequestException(ErrorMessages.CaseCannotBeRejected);

            var reason = dto.Reason.Trim();

            await _unitOfWork.CaseStatusHistory.AddAsync(
                CaseHistoryFactory.Create(missingCase.Id, missingCase.Status, CaseStatus.Rejected, reason), cancellationToken);

            missingCase.Status = CaseStatus.Rejected;
            missingCase.RejectionReason = reason;
            missingCase.ReviewedById = moderatorId;
            missingCase.ReviewedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await TrySendAsync(missingCase.Owner.Email, $"Your case {missingCase.CaseNumber} needs a change", EmailTemplates.CaseRejected(
                    missingCase.Owner.FirstName, missingCase.CaseNumber, PersonName(missingCase), reason, $"{FrontendUrl}/my-cases/{missingCase.Id}"),
                cancellationToken);

            return await BuildDetailsAsync(missingCase, cancellationToken);
        }

        #endregion

        #region Helpers

        private string FrontendUrl => _appSettings.FrontendBaseUrl.TrimEnd('/');

        private static string PersonName(MissingPersonCase missingCase) =>
            $"{missingCase.FirstName} {missingCase.LastName}".Trim();

        private async Task<MissingPersonCase> LoadCaseAsync(Guid caseId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.MissingPersonCase.GetForModerationAsync(caseId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.CaseNotFound);
        }

        private async Task<MissingPersonCase> LoadCaseForReviewAsync(Guid moderatorId, Guid caseId, CancellationToken cancellationToken)
        {
            var missingCase = await LoadCaseAsync(caseId, cancellationToken);

            if (missingCase.OwnerId == moderatorId)
                throw new BadRequestException(ErrorMessages.CannotReviewOwnCase);

            return missingCase;
        }

        private async Task<ModerationCaseDetailsDto> BuildDetailsAsync(MissingPersonCase missingCase, CancellationToken cancellationToken)
        {
            var caseDto = _mapper.Map<CaseDetailsDto>(missingCase);
            caseDto.CanEdit = false;  
            caseDto.CanDelete = false;

            var ownerTotalCases = await _unitOfWork.MissingPersonCase.CountAsync(c => c.OwnerId == missingCase.OwnerId, cancellationToken);

            string? reviewedByName = null;
            if (missingCase.ReviewedById.HasValue)
            {
                var reviewer = await _userManager.FindByIdAsync(missingCase.ReviewedById.Value.ToString());
                reviewedByName = reviewer == null ? null : $"{reviewer.FirstName} {reviewer.LastName}".Trim();
            }

            return new ModerationCaseDetailsDto
            {
                Case = caseDto,
                Owner = _mapper.Map<CaseOwnerDto>(missingCase.Owner),
                OwnerTotalCases = ownerTotalCases,
                ReviewedByName = reviewedByName
            };
        }

        private async Task TrySendAsync(string? toEmail, string subject, string htmlBody, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                return;

            try
            {
                await _emailService.SendAsync(toEmail, subject, htmlBody, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send email '{Subject}' to {Email}", subject, toEmail);
            }
        }

        #endregion
    }
}
