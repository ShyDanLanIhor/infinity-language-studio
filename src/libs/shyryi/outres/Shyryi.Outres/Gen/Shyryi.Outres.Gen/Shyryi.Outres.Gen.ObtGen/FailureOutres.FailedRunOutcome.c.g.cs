using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class FailureOutres
    {
        public static FailureOutres Empty()
        {
            return new FailureOutres();
        }
        public static FailureOutres WithMessage(string message)
        {
            return new FailureOutres(message);
        }

    }
}