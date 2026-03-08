using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedCausedRunResultTemplate
    {
        public static FailedCausedRunResultTemplate<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new FailedCausedRunResultTemplate<TCause, TValue>();
        }

    }
}