namespace HumanLink.Application.Helpers
{
    public static class CaseStatusRules
    {
        public static bool CanOwnerEdit(CaseStatus status) =>
            status is CaseStatus.PendingReview or CaseStatus.Active or CaseStatus.Rejected;

        public static bool CanOwnerDelete(CaseStatus status) =>
            status is CaseStatus.PendingReview or CaseStatus.Rejected;

        public static bool IsPubliclyVisible(CaseStatus status) =>
            status is CaseStatus.Active or CaseStatus.FoundSafe;
    }
}
