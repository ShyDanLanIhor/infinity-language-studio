using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class InvalidOutres
    {
        public static InvalidOutres<TValue> Empty<TValue>()
        {
            return new InvalidOutres<TValue>();
        }
        public static InvalidOutres<TValue> WithMessage<TValue>(string message)
        {
            return new InvalidOutres<TValue>(message);
        }
        public static InvalidOutres<TValue> WithValue<TValue>(TValue value)
        {
            return new InvalidOutres<TValue>(value);
        }
        public static InvalidOutres<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new InvalidOutres<TValue>(value, message);
        }

    }
}