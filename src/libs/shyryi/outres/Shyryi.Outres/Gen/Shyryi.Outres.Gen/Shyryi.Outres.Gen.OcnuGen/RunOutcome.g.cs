using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.Templates.Basic
{
    public partial class RunOutcome
    {
        public static RunOutcome Empty()
        {
            return new RunOutcome();
        }
        public static RunOutcome WithStatus(Shyryi.Essentials.OutcomeResult.OutresStatus status)
        {
            return new RunOutcome(status);
        }
        public static RunOutcome WithMessage(string message)
        {
            return new RunOutcome(message);
        }
        public static RunOutcome With(Shyryi.Essentials.OutcomeResult.OutresStatus status, string message)
        {
            return new RunOutcome(status, message);
        }

    }
}