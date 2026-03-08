using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedRunOutcomeTemplate
    {
        public static FailedRunOutcomeTemplate Empty()
        {
            return new FailedRunOutcomeTemplate();
        }
        public static FailedRunOutcomeTemplate WithMessage(string message)
        {
            return new FailedRunOutcomeTemplate(message);
        }

    }
}