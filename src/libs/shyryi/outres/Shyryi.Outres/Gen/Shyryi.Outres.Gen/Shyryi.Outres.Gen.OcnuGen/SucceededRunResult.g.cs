using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Succeeded
{
    public partial class SucceededRunResult
    {
        public static SucceededRunResult<TValue> WithValue<TValue>(TValue value)
        {
            return new SucceededRunResult<TValue>(value);
        }
        public static SucceededRunResult<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new SucceededRunResult<TValue>(value, message);
        }

    }
}