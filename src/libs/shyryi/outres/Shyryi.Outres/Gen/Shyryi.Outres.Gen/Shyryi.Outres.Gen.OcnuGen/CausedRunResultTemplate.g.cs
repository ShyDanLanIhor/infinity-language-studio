using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class CausedRunResultTemplate
    {
        public static CausedRunResultTemplate<TCause, TValue> Empty<TCause, TValue>()
            where TCause : System.Enum
        {
            return new CausedRunResultTemplate<TCause, TValue>();
        }

    }
}