using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedCausedRunOutcomeTemplate
    {
        public static FailedCausedRunOutcomeTemplate<TCause> Empty<TCause>()
            where TCause : System.Enum
        {
            return new FailedCausedRunOutcomeTemplate<TCause>();
        }

    }
}