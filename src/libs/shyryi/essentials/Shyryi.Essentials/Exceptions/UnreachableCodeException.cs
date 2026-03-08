namespace Shyryi.Essentials.Exceptions;

public sealed class UnreachableCodeException : Exception
{
    public UnreachableCodeException() :
        base(string.Empty)
    {
    }

    public UnreachableCodeException(string? message)
        : base(message)
    {
    }

    public UnreachableCodeException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

}
