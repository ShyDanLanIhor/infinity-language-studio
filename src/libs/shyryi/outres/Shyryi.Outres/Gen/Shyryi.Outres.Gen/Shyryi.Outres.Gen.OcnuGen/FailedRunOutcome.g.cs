using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Failed
{
    public partial class FailedRunOutcome
    {
        public static FailedRunOutcome Empty()
        {
            return new FailedRunOutcome();
        }
        public static FailedRunOutcome WithMessage(string message)
        {
            return new FailedRunOutcome(message);
        }

    }
}