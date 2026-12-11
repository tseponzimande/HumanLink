using HumanLink.Application.DTOs.Cases;
using HumanLink.Application.Exceptions;
using HumanLink.Application.Helpers;
using HumanLink.Application.Interfaces;
using HumanLink.Application.UnitOfWork;
using HumanLink.Domain.Constants;
using HumanLink.Domain.Entities;
using HumanLink.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace HumanLink.Application.Services
{
    public class CaseTimelineService(IUnitOfWork unitOfWork, UserManager<User> userManager) : ICaseTimelineService
    {
        #region Properties and fields

        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly UserManager<User> _userManager = userManager;

        #endregion

        #region Owner

        public async Task<List<CaseTimelineItemDto>> GetOwnerTimelineAsync(Guid ownerId, Guid caseId, CancellationToken cancellationToken = default)
        {
            var missingCase = await _unitOfWork.MissingPersonCase.GetByIdAsync(caseId, cancellationToken);

            if (missingCase == null || missingCase.OwnerId != ownerId)
                throw new NotFoundException(ErrorMessages.CaseNotFound);

            var history = await _unitOfWork.CaseStatusHistory.GetByCaseAsync(caseId, cancellationToken);

            return history
                .Select(h => ToDto(h, h.Note, h.CreatedBy == ownerId ? "You" : h.CreatedBy.HasValue ? "HumanLink moderator" : null))
                .ToList();
        }

        #endregion

        #region Public

        public async Task<List<CaseTimelineItemDto>> GetPublicTimelineAsync(Guid caseId, CancellationToken cancellationToken = default)
        {
            var missingCase = await _unitOfWork.MissingPersonCase.GetByIdAsync(caseId, cancellationToken);

            if (missingCase == null || !CaseStatusRules.IsPubliclyVisible(missingCase.Status))
                throw new NotFoundException(ErrorMessages.CaseNotFound);

            var history = await _unitOfWork.CaseStatusHistory.GetByCaseAsync(caseId, cancellationToken);

            // Only the good milestones are public. Rejections, take-downs and closing notes are private.
            // The note of "found safe" is public on purpose: it is the owner's thank-you message.
            return history
                .Where(h => h.ToStatus is CaseStatus.Active or CaseStatus.FoundSafe)
                .Select(h => ToDto(h, h.ToStatus == CaseStatus.FoundSafe ? h.Note : null, null))
                .ToList();
        }

        #endregion

        #region Moderation

        public async Task<List<CaseTimelineItemDto>> GetModerationTimelineAsync(Guid caseId, CancellationToken cancellationToken = default)
        {
            _ = await _unitOfWork.MissingPersonCase.GetByIdAsync(caseId, cancellationToken)
                ?? throw new NotFoundException(ErrorMessages.CaseNotFound);

            var history = await _unitOfWork.CaseStatusHistory.GetByCaseAsync(caseId, cancellationToken);

            // Look up each person once
            var names = new Dictionary<Guid, string>();
            foreach (var userId in history.Where(h => h.CreatedBy.HasValue).Select(h => h.CreatedBy!.Value).Distinct())
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user != null)
                    names[userId] = $"{user.FirstName} {user.LastName}".Trim();
            }

            return history
                .Select(h => ToDto(h, h.Note,
                    h.CreatedBy.HasValue && names.TryGetValue(h.CreatedBy.Value, out var name) ? name : null))
                .ToList();
        }

        #endregion

        #region Helpers

        private static CaseTimelineItemDto ToDto(CaseStatusHistory history, string? note, string? changedByName)
        {
            return new CaseTimelineItemDto
            {
                Id = history.Id,
                OccurredAt = history.CreatedAt,
                FromStatus = history.FromStatus,
                ToStatus = history.ToStatus,
                Title = CaseStatusRules.DescribeTransition(history.FromStatus, history.ToStatus),
                Note = note,
                ChangedByName = changedByName
            };
        }

        #endregion
    }
}
