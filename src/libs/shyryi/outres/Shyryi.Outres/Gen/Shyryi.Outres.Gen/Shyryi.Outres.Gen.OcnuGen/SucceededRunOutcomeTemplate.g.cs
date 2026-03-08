using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Succeeded
{
    public partial class SucceededRunOutcomeTemplate
    {
        public static SucceededRunOutcomeTemplate Empty()
        {
            return new SucceededRunOutcomeTemplate();
        }
        public static SucceededRunOutcomeTemplate WithMessage(string message)
        {
            return new SucceededRunOutcomeTemplate(message);
        }

    }
}