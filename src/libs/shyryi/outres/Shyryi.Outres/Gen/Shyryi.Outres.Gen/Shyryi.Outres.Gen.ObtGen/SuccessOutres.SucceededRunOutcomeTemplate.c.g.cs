using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class SuccessOutres
    {
        public static SuccessOutres Empty()
        {
            return new SuccessOutres();
        }
        public static SuccessOutres WithMessage(string message)
        {
            return new SuccessOutres(message);
        }

    }
}