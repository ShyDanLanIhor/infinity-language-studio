using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class CausedFailureOutres
    {
        public static CausedFailureOutres<TCause> Empty<TCause>()
            where TCause : System.Enum
        {
            return new CausedFailureOutres<TCause>();
        }

    }
}