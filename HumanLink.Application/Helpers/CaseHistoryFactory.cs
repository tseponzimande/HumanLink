using HumanLink.Domain.Entities;
using HumanLink.Domain.Enums;

namespace HumanLink.Application.Helpers
{
    public static class CaseHistoryFactory
    {
        // Add the result with _unitOfWork.CaseStatusHistory.AddAsync(...) in the same SaveChanges as the status change
        public static CaseStatusHistory Create(Guid caseId, CaseStatus? from, CaseStatus to, string? note = null)
        {
            return new CaseStatusHistory
            {
                MissingPersonCaseId = caseId,
                FromStatus = from,
                ToStatus = to,
                Note = note
            };
        }
    }
}
