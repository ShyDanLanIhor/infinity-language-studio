using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class CausedInvalidOutres
    {
        public static CausedInvalidOutres<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new CausedInvalidOutres<TCause, TValue>();
        }

    }
}