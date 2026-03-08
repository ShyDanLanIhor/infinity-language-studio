using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedRunResult
    {
        public static FailedRunResult<TValue> Empty<TValue>()
        {
            return new FailedRunResult<TValue>();
        }
        public static FailedRunResult<TValue> WithMessage<TValue>(string message)
        {
            return new FailedRunResult<TValue>(message);
        }
        public static FailedRunResult<TValue> WithValue<TValue>(TValue value)
        {
            return new FailedRunResult<TValue>(value);
        }
        public static FailedRunResult<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new FailedRunResult<TValue>(value, message);
        }

    }
}