using HumanLink.Domain.Common;
using HumanLink.Domain.Enums;

namespace HumanLink.Domain.Entities
{
    // One row every time a case changes status. This is the case timeline.
    // Who did it is CreatedBy and when is CreatedAt (both filled in by the DbContext).
    public class CaseStatusHistory : BaseEntity
    {
        public Guid MissingPersonCaseId { get; set; }
        public MissingPersonCase MissingPersonCase { get; set; } = null!;

        // Null for the very first entry (the case was just reported)
        public CaseStatus? FromStatus { get; set; }
        public CaseStatus ToStatus { get; set; }

        // Rejection reason, reunion message, reason for closing...
        public string? Note { get; set; }
    }
}
