using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static partial class OutresMatchingUtil
{
    public static partial class RunResultState
    {

        #region Instantly

        public readonly struct InstantMatchingStartState<TValue>
        {
            internal readonly IRunResult<TValue> Outres { get; }

            public InstantMatchingStartState(IRunResult<TValue> outres)
            {
                Outres = outres;
            }

            #region Returning

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, default)
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, default);

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(TResult? result, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, result)
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, result);

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(Func<TValue, TResult> func, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres.Value))
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres.Value));

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(Func<IRunOutcome, TValue, TResult> func, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres, Outres.Value))
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres, Outres.Value));

            #endregion

            #region Success

            public IInstantMatchingState<TValue> Success(Action action)
            {
                if (Outres.IsSuccessed())
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Success(Action<TValue> action)
            {
                if (Outres.IsSuccessed())
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Success(Action<TValue, IRunOutcome> action)
            {
                if (Outres.IsSuccessed())
                {
                    action(Outres.Value, Outres);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region Failure

            public IInstantMatchingState<TValue> Failure(Action action)
            {
                if (Outres.IsFailed())
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Failure(Action<TValue> action)
            {
                if (Outres.IsFailed())
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Failure(Action<TValue, IRunOutcome> action)
            {
                if (Outres.IsFailed())
                {
                    action(Outres.Value, Outres);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region Is

            public IInstantMatchingState<TValue> Is<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Is<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Is<TMatched>(Action<TValue, TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched matched)
                {
                    action(Outres.Value, matched);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region Not

            public IInstantMatchingState<TValue> Not<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Not<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Not<TMatched>(Action<TValue, IRunOutcome> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action(Outres.Value, Outres);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region Exact

            public IInstantMatchingState<TValue> Exact<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Exact<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Exact<TMatched>(Action<TValue, TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action(Outres.Value, (TMatched)Outres);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region Exact By Type

            public IInstantMatchingState<TValue> Exact(Type matchedType, Action action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Exact(Type matchedType, Action<TValue> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> Exact(Type matchedType, Action<TValue, IRunOutcome> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action(Outres.Value, Outres);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region AssignableTo

            public IInstantMatchingState<TValue> AssignableTo<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> AssignableTo<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> AssignableTo<TMatched>(Action<TValue, TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action(Outres.Value, (TMatched)Outres);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region AssignableTo By Type

            public IInstantMatchingState<TValue> AssignableTo(Type matchedType, Action action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action();
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> AssignableTo(Type matchedType, Action<TValue> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action(Outres.Value);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> AssignableTo(Type matchedType, Action<TValue, IRunOutcome> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action(Outres.Value, Outres);
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region CausedBy

            public IInstantMatchingState<TValue> CausedBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> CausedBy<TCause>(TCause cause, Action<TValue> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value);
                    }
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> CausedBy<TCause>(TCause cause, Action<TValue, IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value, causedOutres);
                    }
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion

            #region NotCauseBy

            public IInstantMatchingState<TValue> NotCauseBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> NotCauseBy<TCause>(TCause cause, Action<TValue> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value);
                    }
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            public IInstantMatchingState<TValue> NotCauseBy<TCause>(TCause cause, Action<TValue, IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value, causedOutres);
                    }
                }

                return new InstantMatchingState<TValue>(Outres);
            }

            #endregion
        }

        public readonly struct InstantMatchingState<TValue> :
            IInstantMatchingState<TValue>
        {
            internal readonly IRunResult<TValue> Outres { get; }

            IRunResult<TValue> IInstantMatchingState<TValue>.Outres => Outres;

            public InstantMatchingState(IRunResult<TValue> outres)
            {
                Outres = outres;
            }
        }

        public interface IInstantMatchingState<TValue>
        {
            internal IRunResult<TValue> Outres { get; }

            #region Returning

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, default)
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, default);

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(TResult? result, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, result)
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, result);

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(Func<TValue, TResult> func, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres.Value))
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres.Value));

            public IReturningInstantMatchingState<TValue, TResult> Returning<TResult>(Func<TValue, IRunOutcome, TResult> func, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres.Value, Outres))
                 : new AlwaysPendingReturningInstantMatchingState<TValue, TResult>(Outres, func(Outres.Value, Outres));

            #endregion

            #region Success

            public IInstantMatchingState<TValue> Success(Action action)
            {
                if (Outres.IsSuccessed())
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> Success(Action<TValue> action)
            {
                if (Outres.IsSuccessed())
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> Success(Action<TValue, IRunOutcome> action)
            {
                if (Outres.IsSuccessed())
                {
                    action(Outres.Value, Outres);
                }

                return this;
            }

            #endregion

            #region Failure

            public IInstantMatchingState<TValue> Failure(Action action)
            {
                if (Outres.IsFailed())
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> Failure(Action<TValue> action)
            {
                if (Outres.IsFailed())
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> Failure(Action<TValue, IRunOutcome> action)
            {
                if (Outres.IsFailed())
                {
                    action(Outres.Value, Outres);
                }

                return this;
            }

            #endregion

            #region Is

            public IInstantMatchingState<TValue> Is<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> Is<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> Is<TMatched>(Action<TValue, TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched matched)
                {
                    action(Outres.Value, matched);
                }

                return this;
            }

            #endregion

            #region Not

            public IInstantMatchingState<TValue> Not<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> Not<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> Not<TMatched>(Action<TValue, IRunOutcome> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action(Outres.Value, Outres);
                }

                return this;
            }

            #endregion

            #region Exact

            public IInstantMatchingState<TValue> Exact<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> Exact<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> Exact<TMatched>(Action<TValue, TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action(Outres.Value, (TMatched)Outres);
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public IInstantMatchingState<TValue> Exact(Type matchedType, Action action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> Exact(Type matchedType, Action<TValue> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> Exact(Type matchedType, Action<TValue, IRunOutcome> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action(Outres.Value, Outres);
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public IInstantMatchingState<TValue> AssignableTo<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> AssignableTo<TMatched>(Action<TValue> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> AssignableTo<TMatched>(Action<TValue, TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action(Outres.Value, (TMatched)Outres);
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public IInstantMatchingState<TValue> AssignableTo(Type matchedType, Action action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState<TValue> AssignableTo(Type matchedType, Action<TValue> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action(Outres.Value);
                }

                return this;
            }

            public IInstantMatchingState<TValue> AssignableTo(Type matchedType, Action<TValue, IRunOutcome> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action(Outres.Value, Outres);
                }

                return this;
            }

            #endregion

            #region CausedBy

            public IInstantMatchingState<TValue> CausedBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return this;
            }

            public IInstantMatchingState<TValue> CausedBy<TCause>(TCause cause, Action<TValue> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value);
                    }
                }

                return this;
            }

            public IInstantMatchingState<TValue> CausedBy<TCause>(TCause cause, Action<TValue, IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value, causedOutres);
                    }
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public IInstantMatchingState<TValue> NotCauseBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return this;
            }

            public IInstantMatchingState<TValue> NotCauseBy<TCause>(TCause cause, Action<TValue> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value);
                    }
                }

                return this;
            }

            public IInstantMatchingState<TValue> NotCauseBy<TCause>(TCause cause, Action<TValue, IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres.Value, causedOutres);
                    }
                }

                return this;
            }

            #endregion
        }

        public readonly struct ExecutedReturningInstantMatchingState<TValue, TReturn> :
            IReturningInstantMatchingState<TValue, TReturn>
        {
            internal readonly IRunResult<TValue> Outres { get; }
            public readonly TReturn? Return { get; }

            IRunResult<TValue> IReturningInstantMatchingState<TValue, TReturn>.Outres => Outres;

            public ExecutedReturningInstantMatchingState(IRunResult<TValue> outres, TReturn? result = default)
            {
                Outres = outres;
                Return = result;
            }

            public IReturningInstantMatchingState<TValue, TReturn> GetExecuted(IRunResult<TValue> outres, TReturn? result = default)
                => GetExecuted(outres, result);
        }

        public readonly struct PendingReturningInstantMatchingState<TValue, TReturn> :
            IReturningInstantMatchingState<TValue, TReturn>
        {
            internal readonly IRunResult<TValue> Outres { get; }
            public readonly TReturn? Return { get; }

            IRunResult<TValue> IReturningInstantMatchingState<TValue, TReturn>.Outres => Outres;

            public PendingReturningInstantMatchingState(IRunResult<TValue> outres, TReturn? result = default)
            {
                Outres = outres;
                Return = result;
            }

            public IReturningInstantMatchingState<TValue, TReturn> GetExecuted(IRunResult<TValue> outres, TReturn? result = default)
                => GetExecuted(outres, result);
        }

        public readonly struct AlwaysPendingReturningInstantMatchingState<TValue, TReturn> :
            IReturningInstantMatchingState<TValue, TReturn>
        {
            internal readonly IRunResult<TValue> Outres { get; }
            public readonly TReturn? Return { get; }

            IRunResult<TValue> IReturningInstantMatchingState<TValue, TReturn>.Outres => Outres;

            public AlwaysPendingReturningInstantMatchingState(IRunResult<TValue> outres, TReturn? result = default)
            {
                Outres = outres;
                Return = result;
            }

            public IReturningInstantMatchingState<TValue, TReturn> GetExecuted(IRunResult<TValue> outres, TReturn? result = default)
                => new AlwaysPendingReturningInstantMatchingState<TValue, TReturn>(outres, result);
        }

        public interface IReturningInstantMatchingState<TValue, TReturn>
        {
            internal IRunResult<TValue> Outres { get; }
            public TReturn? Return { get; }

            public IReturningInstantMatchingState<TValue, TReturn> GetExecuted(IRunResult<TValue> outres, TReturn? result = default);

            internal bool CanExecute => this is ExecutedReturningInstantMatchingState<TValue, TReturn>;

            #region Success

            public IReturningInstantMatchingState<TValue, TReturn> Success(Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Success(Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Success(Func<TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Success(Func<IRunOutcome, TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var result = func(Outres, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Failure

            public IReturningInstantMatchingState<TValue, TReturn> Failure(Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Failure(Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Failure(Func<TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Failure(Func<IRunOutcome, TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var result = func(Outres, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Is

            public IReturningInstantMatchingState<TValue, TReturn> Is<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched)
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Is<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched)
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Is<TMatched>(Func<TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched)
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Is<TMatched>(Func<TMatched, TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched matched)
                {
                    var result = func(matched, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Not

            public IReturningInstantMatchingState<TValue, TReturn> Not<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Not<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Not<TMatched>(Func<TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Not<TMatched>(Func<IRunOutcome, TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched matched)
                {
                    var result = func(Outres, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Exact

            public IReturningInstantMatchingState<TValue, TReturn> Exact<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Exact<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Exact<TMatched>(Func<TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Exact<TMatched>(Func<TMatched, TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var result = func((TMatched)Outres, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public IReturningInstantMatchingState<TValue, TReturn> Exact(Type matchedType, Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Exact(Type matchedType, Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Exact(Type matchedType, Func<TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> Exact(Type matchedType, Func<IRunOutcome, TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var result = func(Outres, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo<TMatched>(Func<TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo<TMatched>(Func<TMatched, TValue, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var result = func((TMatched)Outres, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo(Type matchedType, Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo(Type matchedType, Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo(Type matchedType, Func<TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var result = func(Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> AssignableTo(Type matchedType, Func<IRunOutcome, TValue, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var result = func(Outres, Outres.Value, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region CausedBy

            public IReturningInstantMatchingState<TValue, TReturn> CausedBy<TCause>(TCause cause, Func<TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        var result = func();
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> CausedBy<TCause>(TCause cause, Func<TReturn?, TReturn> func)
    where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        var result = func(Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> CausedBy<TCause>(TCause cause, Func<TValue, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        var result = func(Outres.Value, Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> CausedBy<TCause>(TCause cause, Func<IRunOutcome, TValue, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        var result = func(causedOutres, Outres.Value, Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public IReturningInstantMatchingState<TValue, TReturn> NotCauseBy<TCause>(TCause cause, Func<TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        var result = func();
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> NotCauseBy<TCause>(TCause cause, Func<TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        var result = func(Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> NotCauseBy<TCause>(TCause cause, Func<TValue, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        var result = func(Outres.Value, Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            public IReturningInstantMatchingState<TValue, TReturn> NotCauseBy<TCause>(TCause cause, Func<IRunOutcome, TValue, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedResult<TCause, TValue> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        var result = func(causedOutres, Outres.Value, Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            #endregion
        }

        #endregion
    }
}
