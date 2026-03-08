using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class CausedRunResult
    {
        public static CausedRunResult<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new CausedRunResult<TCause, TValue>();
        }

    }
}