using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Succeeded
{
    public partial class SucceededCausedRunResult
    {
        public static SucceededCausedRunResult<TCause, TValue> WithValue<TCause, TValue>(TValue value)
            where TCause : System.Enum
        {
            return new SucceededCausedRunResult<TCause, TValue>(value);
        }

    }
}