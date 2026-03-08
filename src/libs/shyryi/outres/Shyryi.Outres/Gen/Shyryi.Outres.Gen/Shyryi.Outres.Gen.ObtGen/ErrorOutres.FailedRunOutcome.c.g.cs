using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class ErrorOutres
    {
        public static ErrorOutres Empty()
        {
            return new ErrorOutres();
        }
        public static ErrorOutres WithMessage(string message)
        {
            return new ErrorOutres(message);
        }

    }
}