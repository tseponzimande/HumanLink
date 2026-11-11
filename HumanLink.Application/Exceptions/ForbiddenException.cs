namespace HumanLink.Application.Exceptions
{
    public class ForbiddenException(string message = ErrorMessages.Forbidden) : Exception(message)
    {
    }
}