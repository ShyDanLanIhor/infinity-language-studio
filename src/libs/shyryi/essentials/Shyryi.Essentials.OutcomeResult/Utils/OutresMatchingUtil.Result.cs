using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static partial class OutresMatchingUtil
{
    public static partial class RunResultState
    {
        public readonly struct MatchingStartState<TValue>
        {
            internal readonly IRunResult<TValue> Outres { get; }

            public MatchingStartState(IRunResult<TValue> outres)
            {
                Outres = outres;
            }

            public InstantMatchingStartState<TValue> Instantly()
                => new InstantMatchingStartState<TValue>(Outres);
        }
    }

    public static RunResultState.MatchingStartState<TValue> MatchAsResult<TValue>(this IRunResult<TValue> outres)
        => new RunResultState.MatchingStartState<TValue>(outres);
}
