using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class UnauthorizedOutres
    {
        public static UnauthorizedOutres<TValue> Empty<TValue>()
        {
            return new UnauthorizedOutres<TValue>();
        }
        public static UnauthorizedOutres<TValue> WithMessage<TValue>(string message)
        {
            return new UnauthorizedOutres<TValue>(message);
        }
        public static UnauthorizedOutres<TValue> WithValue<TValue>(TValue value)
        {
            return new UnauthorizedOutres<TValue>(value);
        }
        public static UnauthorizedOutres<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new UnauthorizedOutres<TValue>(value, message);
        }

    }
}