using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class CausedErrorOutres
    {
        public static CausedErrorOutres<TCause> Empty<TCause>()
            where TCause : System.Enum
        {
            return new CausedErrorOutres<TCause>();
        }

    }
}