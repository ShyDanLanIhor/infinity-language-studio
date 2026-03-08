using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class RunResultTemplate
    {
        public static RunResultTemplate<TValue> Empty<TValue>()
        {
            return new RunResultTemplate<TValue>();
        }
        public static RunResultTemplate<TValue> WithMessage<TValue>(string message)
        {
            return new RunResultTemplate<TValue>(message);
        }
        public static RunResultTemplate<TValue> WithValue<TValue>(TValue value)
        {
            return new RunResultTemplate<TValue>(value);
        }
        public static RunResultTemplate<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new RunResultTemplate<TValue>(value, message);
        }
        public static RunResultTemplate<TValue> With<TValue>(Shyryi.Essentials.OutcomeResult.OutresStatus status, TValue value, string message)
        {
            return new RunResultTemplate<TValue>(status, value, message);
        }

    }
}