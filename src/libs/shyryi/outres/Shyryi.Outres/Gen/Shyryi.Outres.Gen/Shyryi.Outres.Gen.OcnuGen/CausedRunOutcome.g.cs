using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class CausedRunOutcome
    {
        public static CausedRunOutcome<TCause> Empty<TCause>()
            where TCause : System.Enum
        {
            return new CausedRunOutcome<TCause>();
        }

    }
}