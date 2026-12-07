namespace HumanLink.Application.Helpers;

public static class EmailTemplates
{
    private static readonly string TemplatesPath = Path.Combine(AppContext.BaseDirectory, "Templates", "Emails");

    public static string ConfirmEmail(string firstName, string link)
    {
        return BuildEmail("Confirm your email", "ConfirmEmail.html", firstName, link);
    }

    public static string ResetPassword(string firstName, string link)
    {
        return BuildEmail("Reset your password", "ResetPassword.html", firstName, link);
    }

    public static string CaseApproved(string ownerFirstName, string caseNumber, string personName, string link)
    {
        return BuildEmail("Your case has been approved", "CaseApproved.html", ownerFirstName, link, caseNumber, personName);
    }

    public static string CaseRejected(string ownerFirstName, string caseNumber, string personName, string reason, string link)
    {
        return BuildEmail("Your case needs an update", "CaseRejected.html", ownerFirstName, link, caseNumber, personName, reason);
    }

    private static string BuildEmail(string subject, string templateName, string firstName, string link, string caseNumber = "", string personName = "", string reason = "")
    {
        var baseTemplate = File.ReadAllText(Path.Combine(TemplatesPath, "BaseTemplate.html"));

        var contentTemplate = File.ReadAllText(Path.Combine(TemplatesPath, templateName));

        contentTemplate = contentTemplate
            .Replace("{{FirstName}}", WebUtility.HtmlEncode(firstName))
            .Replace("{{Link}}", WebUtility.HtmlEncode(link))
            .Replace("{{CaseNumber}}", WebUtility.HtmlEncode(caseNumber))
            .Replace("{{PersonName}}", WebUtility.HtmlEncode(personName))
            .Replace("{{Reason}}", WebUtility.HtmlEncode(reason));

        return baseTemplate
            .Replace("{{Subject}}", WebUtility.HtmlEncode(subject))
            .Replace("{{Content}}", contentTemplate);
    }
}