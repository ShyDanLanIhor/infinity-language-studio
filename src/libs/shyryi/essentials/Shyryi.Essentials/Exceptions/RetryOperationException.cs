using System.ComponentModel;

namespace Shyryi.Essentials.Exceptions;

[TypeConverter]
public class RetryOperationException :
    Exception
{
    public RetryOperationException() { }

    public RetryOperationException(string message) :
        base(message)
    {
    }

    public RetryOperationException(string message, Exception innerException) :
        base(message, innerException)
    {
    }
}
