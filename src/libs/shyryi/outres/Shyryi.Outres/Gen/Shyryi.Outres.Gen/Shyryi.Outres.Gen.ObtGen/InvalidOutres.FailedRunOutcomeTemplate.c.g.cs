using Shyryi.Essentials.OutcomeResult;

namespace Shyryi.Outres.Entities.OutresBases
{
    public partial class InvalidOutres
    {
        public static InvalidOutres Empty()
        {
            return new InvalidOutres();
        }
        public static InvalidOutres WithMessage(string message)
        {
            return new InvalidOutres(message);
        }

    }
}