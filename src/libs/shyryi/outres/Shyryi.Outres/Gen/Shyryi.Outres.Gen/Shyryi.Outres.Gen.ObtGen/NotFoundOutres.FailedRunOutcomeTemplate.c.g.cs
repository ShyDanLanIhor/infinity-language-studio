using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class NotFoundOutres
    {
        public static NotFoundOutres Empty()
        {
            return new NotFoundOutres();
        }
        public static NotFoundOutres WithMessage(string message)
        {
            return new NotFoundOutres(message);
        }

    }
}