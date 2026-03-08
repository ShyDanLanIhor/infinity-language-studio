using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class CausedSuccessOutres
    {
        public static CausedSuccessOutres<TCause, TValue> WithValue<TCause, TValue>(TValue value)
            where TCause : System.Enum
        {
            return new CausedSuccessOutres<TCause, TValue>(value);
        }

    }
}