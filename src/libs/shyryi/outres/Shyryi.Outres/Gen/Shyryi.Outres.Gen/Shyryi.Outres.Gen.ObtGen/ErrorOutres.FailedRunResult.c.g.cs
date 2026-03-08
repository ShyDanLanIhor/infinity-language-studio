using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class ErrorOutres
    {
        public static ErrorOutres<TValue> Empty<TValue>()
        {
            return new ErrorOutres<TValue>();
        }
        public static ErrorOutres<TValue> WithMessage<TValue>(string message)
        {
            return new ErrorOutres<TValue>(message);
        }
        public static ErrorOutres<TValue> WithValue<TValue>(TValue value)
        {
            return new ErrorOutres<TValue>(value);
        }
        public static ErrorOutres<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new ErrorOutres<TValue>(value, message);
        }

    }
}