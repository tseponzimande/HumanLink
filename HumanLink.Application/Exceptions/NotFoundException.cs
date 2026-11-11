namespace HumanLink.Application.Exceptions
{
    public class NotFoundException(string message = ErrorMessages.NotFound) : Exception(message)
    {
    }
}