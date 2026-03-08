using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class UnauthorizedOutres
    {
        public static UnauthorizedOutres Empty()
        {
            return new UnauthorizedOutres();
        }
        public static UnauthorizedOutres WithMessage(string message)
        {
            return new UnauthorizedOutres(message);
        }

    }
}