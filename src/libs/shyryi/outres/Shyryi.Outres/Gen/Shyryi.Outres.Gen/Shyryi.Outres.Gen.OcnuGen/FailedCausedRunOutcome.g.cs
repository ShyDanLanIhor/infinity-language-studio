using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedCausedRunOutcome
    {
        public static FailedCausedRunOutcome<TCause> Empty<TCause>()
            where TCause : System.Enum
        {
            return new FailedCausedRunOutcome<TCause>();
        }

    }
}