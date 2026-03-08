using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class NotFoundOutres
    {
        public static NotFoundOutres<TValue> Empty<TValue>()
        {
            return new NotFoundOutres<TValue>();
        }
        public static NotFoundOutres<TValue> WithMessage<TValue>(string message)
        {
            return new NotFoundOutres<TValue>(message);
        }
        public static NotFoundOutres<TValue> WithValue<TValue>(TValue value)
        {
            return new NotFoundOutres<TValue>(value);
        }
        public static NotFoundOutres<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new NotFoundOutres<TValue>(value, message);
        }

    }
}