using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedCausedRunResult
    {
        public static FailedCausedRunResult<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new FailedCausedRunResult<TCause, TValue>();
        }

    }
}