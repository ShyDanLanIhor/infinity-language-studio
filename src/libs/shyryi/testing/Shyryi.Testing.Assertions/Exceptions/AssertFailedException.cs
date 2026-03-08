namespace Shyryi.Testing.Assertions.Exceptions;

public class AssertFailedException :
    Exception
{
    public AssertFailedException(string message) :
        base(message)
    {
    }
}
