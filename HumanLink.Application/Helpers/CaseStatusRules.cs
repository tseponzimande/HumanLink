namespace HumanLink.Application.Helpers
{
    public static class CaseStatusRules
    {
        private static readonly CaseStatus[] EndStatuses =
            [CaseStatus.FoundSafe, CaseStatus.FoundDeceased, CaseStatus.Closed];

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

        #region Lifecycle (found / closed / reopen)

        public static bool CanChangeLifecycleStatus(CaseStatus from, CaseStatus to)
        {
            if (from == CaseStatus.Active)
                return EndStatuses.Contains(to);

            if (EndStatuses.Contains(from))
                return to == CaseStatus.Active;

            return false;
        }

        public static bool IsEndStatus(CaseStatus status) => EndStatuses.Contains(status);

        public static string DescribeTransition(CaseStatus? from, CaseStatus to)
        {
            return (from, to) switch
            {
                (null, _) => "Case reported and sent for review",
                (CaseStatus.PendingReview, CaseStatus.Active) => "Case approved and made public",
                (CaseStatus.PendingReview, CaseStatus.Rejected) => "Case rejected by a moderator",
                (CaseStatus.Active, CaseStatus.Rejected) => "Case taken down by a moderator",
                (CaseStatus.Rejected, CaseStatus.PendingReview) => "Case updated and sent for review again",
                (CaseStatus.Active, CaseStatus.FoundSafe) => "Found safe",
                (CaseStatus.Active, CaseStatus.FoundDeceased) => "Found deceased",
                (CaseStatus.Active, CaseStatus.Closed) => "Case closed",
                (_, CaseStatus.Active) => "Case reopened",
                _ => $"Status changed to {to}"
            };
        }

        #endregion
    }
}