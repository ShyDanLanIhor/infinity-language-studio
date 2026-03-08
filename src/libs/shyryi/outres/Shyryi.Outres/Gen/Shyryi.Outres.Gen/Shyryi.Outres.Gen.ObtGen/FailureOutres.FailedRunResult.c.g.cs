using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class FailureOutres
    {
        public static FailureOutres<TValue> Empty<TValue>()
        {
            return new FailureOutres<TValue>();
        }
        public static FailureOutres<TValue> WithMessage<TValue>(string message)
        {
            return new FailureOutres<TValue>(message);
        }
        public static FailureOutres<TValue> WithValue<TValue>(TValue value)
        {
            return new FailureOutres<TValue>(value);
        }
        public static FailureOutres<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new FailureOutres<TValue>(value, message);
        }

    }
}