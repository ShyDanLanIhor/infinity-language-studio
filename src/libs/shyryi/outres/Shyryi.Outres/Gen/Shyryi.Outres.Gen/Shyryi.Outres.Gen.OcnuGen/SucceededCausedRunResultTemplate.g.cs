using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Succeeded
{
    public partial class SucceededCausedRunResultTemplate
    {
        public static SucceededCausedRunResultTemplate<TCause, TValue> WithValue<TCause, TValue>(TValue value)
            where TCause : System.Enum
        {
            return new SucceededCausedRunResultTemplate<TCause, TValue>(value);
        }

    }
}