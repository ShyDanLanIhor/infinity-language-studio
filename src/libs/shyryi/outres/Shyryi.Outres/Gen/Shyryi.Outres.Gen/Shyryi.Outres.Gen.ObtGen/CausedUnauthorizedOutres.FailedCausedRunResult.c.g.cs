using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class CausedUnauthorizedOutres
    {
        public static CausedUnauthorizedOutres<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new CausedUnauthorizedOutres<TCause, TValue>();
        }

    }
}