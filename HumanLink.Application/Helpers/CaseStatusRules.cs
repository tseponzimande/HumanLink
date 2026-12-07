namespace HumanLink.Application.Helpers
{
    public static class CaseStatusRules
    {
        #region Owner

        public static bool CanOwnerEdit(CaseStatus status) =>
            status is CaseStatus.PendingReview or CaseStatus.Active or CaseStatus.Rejected;

        public static bool CanOwnerDelete(CaseStatus status) =>
            status is CaseStatus.PendingReview or CaseStatus.Rejected;

        #endregion

        #region Public

        public static bool IsPubliclyVisible(CaseStatus status) =>
            status is CaseStatus.Active or CaseStatus.FoundSafe;

        #endregion

        #region Moderation

        public static bool CanApprove(CaseStatus status) =>
            status is CaseStatus.PendingReview;

        public static bool CanReject(CaseStatus status) =>
            status is CaseStatus.PendingReview or CaseStatus.Active;

        #endregion
    }
}
