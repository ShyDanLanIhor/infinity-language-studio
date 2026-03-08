using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class RunResult
    {
        public static RunResult<TValue> Empty<TValue>()
        {
            return new RunResult<TValue>();
        }
        public static RunResult<TValue> WithMessage<TValue>(string message)
        {
            return new RunResult<TValue>(message);
        }
        public static RunResult<TValue> WithValue<TValue>(TValue value)
        {
            return new RunResult<TValue>(value);
        }
        public static RunResult<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new RunResult<TValue>(value, message);
        }
        public static RunResult<TValue> With<TValue>(Shyryi.Essentials.OutcomeResult.OutresStatus status, TValue value, string message)
        {
            return new RunResult<TValue>(status, value, message);
        }

    }
}