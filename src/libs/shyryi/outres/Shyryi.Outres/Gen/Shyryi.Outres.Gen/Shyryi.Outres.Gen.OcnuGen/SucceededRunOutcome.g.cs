using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Succeeded
{
    public partial class SucceededRunOutcome
    {
        public static SucceededRunOutcome Empty()
        {
            return new SucceededRunOutcome();
        }
        public static SucceededRunOutcome WithMessage(string message)
        {
            return new SucceededRunOutcome(message);
        }

    }
}