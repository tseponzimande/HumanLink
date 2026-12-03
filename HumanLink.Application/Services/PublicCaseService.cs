namespace HumanLink.Application.Services
{
    public class PublicCaseService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<PublicCaseService> logger) : IPublicCaseService
    {
        #region Properties and fields

        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<PublicCaseService> _logger = logger;

        #endregion

        #region List

        public async Task<PagedResult<PublicCaseListItemDto>> GetCasesAsync(PublicCaseQueryParams query, CancellationToken cancellationToken = default)
        {
            try
            {
                if (query.MinAge.HasValue && query.MaxAge.HasValue && query.MinAge > query.MaxAge)
                    throw new BadRequestException(ErrorMessages.InvalidAgeRange);

                if (query.LastSeenFrom.HasValue && query.LastSeenTo.HasValue && query.LastSeenFrom > query.LastSeenTo)
                    throw new BadRequestException(ErrorMessages.InvalidDateRange);

                query.LastSeenFrom = ToUtc(query.LastSeenFrom);
                query.LastSeenTo = ToUtc(query.LastSeenTo);

                var page = await _unitOfWork.MissingPersonCase.GetPublicPagedAsync(query, cancellationToken);

                return new PagedResult<PublicCaseListItemDto>
                {
                    Items = _mapper.Map<List<PublicCaseListItemDto>>(page.Items),
                    PageNumber = page.PageNumber,
                    PageSize = page.PageSize,
                    TotalCount = page.TotalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Details

        public async Task<PublicCaseDetailsDto> GetCaseAsync(Guid caseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var missingCase = await _unitOfWork.MissingPersonCase.GetByIdWithPhotosAsync(caseId, cancellationToken);
                return BuildPublicDetails(missingCase);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
                throw;
            }
        }



        public async Task<PublicCaseDetailsDto> GetCaseByNumberAsync(string caseNumber, CancellationToken cancellationToken = default)
        {
            try
            {
                var missingCase = await _unitOfWork.MissingPersonCase.GetByCaseNumberAsync(caseNumber.Trim().ToUpperInvariant(), cancellationToken);
                return BuildPublicDetails(missingCase);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
                throw;
            }
        }

        #endregion

        #region Helpers

        private PublicCaseDetailsDto BuildPublicDetails(MissingPersonCase? missingCase)
        {
            try
            {
                if (missingCase == null || !CaseStatusRules.IsPubliclyVisible(missingCase.Status))
                    throw new NotFoundException(ErrorMessages.CaseNotFound);

                var details = _mapper.Map<PublicCaseDetailsDto>(missingCase);

                details.ContactIsPublic = missingCase.ShowContactPublicly;
                if (missingCase.ShowContactPublicly)
                {
                    details.ContactName = missingCase.ContactName;
                    details.ContactPhone = missingCase.ContactPhone;
                    details.ContactEmail = missingCase.ContactEmail;
                }

                var until = missingCase.ClosedAt ?? DateTime.UtcNow;
                details.DaysMissing = Math.Max(0, (int)Math.Floor((until - missingCase.LastSeenAt).TotalDays));

                return details;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occured : {ex.Message}");
                throw;
            }
        }

        private static DateTime? ToUtc(DateTime? value)
        {
            if (!value.HasValue)
                return null;

            return value.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : value.Value.ToUniversalTime();
        }

        #endregion
    }
}
