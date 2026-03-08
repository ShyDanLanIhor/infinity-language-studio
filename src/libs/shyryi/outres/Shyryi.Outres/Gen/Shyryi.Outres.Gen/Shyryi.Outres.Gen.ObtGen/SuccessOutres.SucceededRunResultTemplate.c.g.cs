using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class SuccessOutres
    {
        public static SuccessOutres<TValue> WithValue<TValue>(TValue value)
        {
            return new SuccessOutres<TValue>(value);
        }
        public static SuccessOutres<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new SuccessOutres<TValue>(value, message);
        }

    }
}