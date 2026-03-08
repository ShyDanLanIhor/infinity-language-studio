using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static partial class OutresMatchingUtil
{
    public static partial class RunOutcomeState
    {
        public readonly struct MatchingStartState
        {
            internal readonly IRunOutcome Outres { get; }

            public MatchingStartState(IRunOutcome outres)
            {
                Outres = outres;
            }

            public InstantMatchingStartState Instantly()
                => new InstantMatchingStartState(Outres);

            public SyncMatchingStartState Synchronously()
                => new SyncMatchingStartState(Outres);

            public AsyncMatchingStartState Asynchronously()
                => new AsyncMatchingStartState(Outres);
        }
    }

    public static RunOutcomeState.MatchingStartState MatchAsOutcome<TValue>(this IRunOutcome outres)
        => new RunOutcomeState.MatchingStartState(outres);
}
