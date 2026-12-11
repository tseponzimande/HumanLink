namespace HumanLink.Domain.Constants
{
    public static class ErrorMessages
    {
        public const string NotFound = "The requested resource was not found.";
        public const string Unauthorized = "You are not authorised to perform this action.";
        public const string Forbidden = "You do not have permission to access this resource.";
        public const string ValidationFailed = "One or more validation errors occurred.";
        public const string InternalServerError = "Something went wrong. Please try again later.";
        public const string CaseNotFound = "Missing person case not found.";
        public const string UserNotFound = "User not found.";
        public const string InvalidCredentials = "Invalid email or password.";
        public const string EmailAlreadyRegistered = "An account with this email already exists.";
        public const string EmailNotConfirmed = "Please confirm your email address before logging in.";
        public const string AccountDeactivated = "This account has been deactivated.";
        public const string AccountLockedOut = "This account is temporarily locked after too many failed attempts. Please try again later.";
        public const string InvalidRefreshToken = "The refresh token is invalid or has expired.";
        public const string InvalidConfirmationLink = "The confirmation link is invalid or has expired.";
        public const string InvalidResetLink = "The password reset link is invalid or has expired.";
        public const string IncorrectCurrentPassword = "Your current password is incorrect.";
        public const string IncorrectPassword = "The password you entered is incorrect.";
        public const string InvalidRole = "One or more roles are not valid.";
        public const string CannotRemoveOwnAdminRole = "You cannot remove your own Admin role.";
        public const string CannotDeactivateSelf = "You cannot deactivate your own account from the admin area.";
        public const string LastAdmin = "This action would leave the platform without an active Admin.";
        public const string CaseNotEditable = "Closed cases can no longer be edited.";
        public const string CaseNotDeletable = "Only pending or rejected cases can be deleted. Close the case instead.";
        public const string TooManyPendingCases = "You already have several cases waiting for review. Please wait until they are reviewed before adding more.";
        public const string LastSeenInFuture = "The date last seen cannot be in the future.";
        public const string DateOfBirthInFuture = "The date of birth cannot be in the future.";
        public const string ChildCategoryAgeMismatch = "The Child category is only for people under 18.";
        public const string AdultCategoryAgeMismatch = "The Adult and Elderly categories are for people aged 18 or older.";
        public const string CloseNoteRequired = "Please say why the case is being closed (at least 5 characters).";
        public const string CaseNotPendingReview = "Only cases waiting for review can be approved.";
        public const string CaseCannotBeRejected = "Only pending or active cases can be rejected.";
        public const string CaseNeedsPhoto = "A case needs at least one photo before it can be approved. Reject it with a reason so the owner can add one.";
        public const string CannotReviewOwnCase = "You cannot review your own case. Another moderator has to do it.";
        public const string InvalidAgeRange = "The minimum age cannot be greater than the maximum age.";
        public const string InvalidDateRange = "The 'last seen from' date cannot be after the 'last seen to' date.";
        public const string PhotoNotFound = "Photo not found.";
        public const string TooManyPhotos = "A case can have up to 5 photos. Delete one before adding another.";
        public const string InvalidCasePhoto = "Only JPG, PNG and WebP photos up to 5 MB are allowed.";
        public const string InvalidImage = "Only JPG, PNG and WebP images up to 2 MB are allowed.";
        public const string TooManyRequests = "You are sending too many requests. Please wait a while and try again.";
    }
}
