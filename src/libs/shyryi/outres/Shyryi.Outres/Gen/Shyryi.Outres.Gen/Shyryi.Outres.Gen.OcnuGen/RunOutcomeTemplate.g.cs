using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class RunOutcomeTemplate
    {
        public static RunOutcomeTemplate Empty()
        {
            return new RunOutcomeTemplate();
        }
        public static RunOutcomeTemplate WithStatus(Shyryi.Essentials.OutcomeResult.OutresStatus status)
        {
            return new RunOutcomeTemplate(status);
        }
        public static RunOutcomeTemplate WithMessage(string message)
        {
            return new RunOutcomeTemplate(message);
        }
        public static RunOutcomeTemplate With(Shyryi.Essentials.OutcomeResult.OutresStatus status, string message)
        {
            return new RunOutcomeTemplate(status, message);
        }

    }
}