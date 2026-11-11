namespace HumanLink.Application.Exceptions
{
    public class UnauthorizedException(string message = ErrorMessages.Unauthorized) : Exception(message)
    {
    }
}