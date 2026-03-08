using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Succeeded
{
    public partial class SucceededRunResultTemplate
    {
        public static SucceededRunResultTemplate<TValue> WithValue<TValue>(TValue value)
        {
            return new SucceededRunResultTemplate<TValue>(value);
        }
        public static SucceededRunResultTemplate<TValue> WithMessagedValue<TValue>(TValue value, string message)
        {
            return new SucceededRunResultTemplate<TValue>(value, message);
        }

    }
}