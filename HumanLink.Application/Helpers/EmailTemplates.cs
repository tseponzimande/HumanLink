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

    private static string BuildEmail(string subject, string templateName, string firstName, string link)
    {
        var baseTemplate = File.ReadAllText(Path.Combine(TemplatesPath, "BaseTemplate.html"));

        var contentTemplate = File.ReadAllText(Path.Combine(TemplatesPath, templateName));

        contentTemplate = contentTemplate.Replace("{{FirstName}}", WebUtility.HtmlEncode(firstName))
            .Replace("{{Link}}", WebUtility.HtmlEncode(link));

        return baseTemplate.Replace("{{Subject}}", WebUtility.HtmlEncode(subject))
            .Replace("{{Content}}", contentTemplate);
    }
}

