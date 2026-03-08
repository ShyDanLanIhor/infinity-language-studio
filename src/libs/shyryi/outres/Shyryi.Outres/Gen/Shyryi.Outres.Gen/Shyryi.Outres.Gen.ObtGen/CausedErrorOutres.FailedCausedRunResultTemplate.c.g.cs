using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class CausedErrorOutres
    {
        public static CausedErrorOutres<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new CausedErrorOutres<TCause, TValue>();
        }

    }
}