using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class CausedRunOutcomeTemplate
    {
        public static CausedRunOutcomeTemplate<TCause> Empty<TCause>()
            where TCause : System.Enum
        {
            return new CausedRunOutcomeTemplate<TCause>();
        }

    }
}