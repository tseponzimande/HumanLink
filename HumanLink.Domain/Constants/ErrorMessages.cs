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
    }
}