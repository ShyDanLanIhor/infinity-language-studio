using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedRunResultTemplate
    {
        public static FailedRunResultTemplate<TValue> Empty<TValue>()
        {
            return new FailedRunResultTemplate<TValue>();
        }
        public static FailedRunResultTemplate<TValue> WithMessage<TValue>(string message)
        {
            return new FailedRunResultTemplate<TValue>(message);
        }
        public static FailedRunResultTemplate<TValue> WithValue<TValue>(TValue value)
        {
            return new FailedRunResultTemplate<TValue>(value);
        }
        public static FailedRunResultTemplate<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new FailedRunResultTemplate<TValue>(value, message);
        }

    }
}