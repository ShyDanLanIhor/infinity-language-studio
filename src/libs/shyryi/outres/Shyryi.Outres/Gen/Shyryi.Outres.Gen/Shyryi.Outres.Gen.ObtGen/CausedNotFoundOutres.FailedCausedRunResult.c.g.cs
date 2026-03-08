using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class CausedNotFoundOutres
    {
        public static CausedNotFoundOutres<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new CausedNotFoundOutres<TCause, TValue>();
        }

    }
}