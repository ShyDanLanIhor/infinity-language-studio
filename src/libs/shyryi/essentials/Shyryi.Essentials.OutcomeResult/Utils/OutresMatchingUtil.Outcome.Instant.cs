using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static partial class OutresMatchingUtil
{
    public static partial class RunOutcomeState
    {
        #region Instantly

        public readonly struct InstantMatchingStartState
        {
            internal readonly IRunOutcome Outres { get; }

            public InstantMatchingStartState(IRunOutcome outres)
            {
                Outres = outres;
            }

            #region Returning

            public IReturningInstantMatchingState<TResult> Returning<TResult>(bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TResult>(Outres, default)
                 : new AlwaysPendingReturningInstantMatchingState<TResult>(Outres, default);

            public IReturningInstantMatchingState<TResult> Returning<TResult>(TResult? result, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TResult>(Outres, result)
                 : new AlwaysPendingReturningInstantMatchingState<TResult>(Outres, result);

            #endregion

            #region Success

            public IInstantMatchingState Success(Action action)
            {
                if (Outres.IsSuccessed())
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState Success(Action<IRunOutcome> action)
            {
                if (Outres.IsSuccessed())
                {
                    action(Outres);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region Failure

            public IInstantMatchingState Failure(Action action)
            {
                if (Outres.IsFailed())
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState Failure(Action<IRunOutcome> action)
            {
                if (Outres.IsFailed())
                {
                    action(Outres);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region Is

            public IInstantMatchingState Is<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState Is<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched matched)
                {
                    action(matched);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region Not

            public IInstantMatchingState Not<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState Not<TMatched>(Action<IRunOutcome> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action(Outres);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region Exact

            public IInstantMatchingState Exact<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState Exact<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action((TMatched)Outres);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region Exact By Type

            public IInstantMatchingState Exact(Type matchedType, Action action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState Exact(Type matchedType, Action<IRunOutcome> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action(Outres);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region AssignableTo

            public IInstantMatchingState AssignableTo<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState AssignableTo<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action((TMatched)Outres);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region AssignableTo By Type

            public IInstantMatchingState AssignableTo(Type matchedType, Action action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action();
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState AssignableTo(Type matchedType, Action<IRunOutcome> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action(Outres);
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region CausedBy

            public IInstantMatchingState CausedBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState CausedBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres);
                    }
                }

                return new InstantMatchingState(Outres);
            }

            #endregion

            #region NotCauseBy

            public IInstantMatchingState NotCauseBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return new InstantMatchingState(Outres);
            }

            public IInstantMatchingState NotCauseBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres);
                    }
                }

                return new InstantMatchingState(Outres);
            }

            #endregion
        }

        public readonly struct InstantMatchingState :
            IInstantMatchingState
        {
            internal readonly IRunOutcome Outres { get; }

            IRunOutcome IInstantMatchingState.Outres => Outres;

            public InstantMatchingState(IRunOutcome outres)
            {
                Outres = outres;
            }
        }

        public interface IInstantMatchingState
        {
            internal IRunOutcome Outres { get; }

            #region Returning

            public IReturningInstantMatchingState<TResult> Returning<TResult>(bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TResult>(Outres, default)
                 : new AlwaysPendingReturningInstantMatchingState<TResult>(Outres, default);

            public IReturningInstantMatchingState<TResult> Returning<TResult>(TResult? result, bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningInstantMatchingState<TResult>(Outres, result)
                 : new AlwaysPendingReturningInstantMatchingState<TResult>(Outres, result);

            #endregion

            #region Success

            public IInstantMatchingState Success(Action action)
            {
                if (Outres.IsSuccessed())
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState Success(Action<IRunOutcome> action)
            {
                if (Outres.IsSuccessed())
                {
                    action(Outres);
                }

                return this;
            }

            #endregion

            #region Failure

            public IInstantMatchingState Failure(Action action)
            {
                if (Outres.IsFailed())
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState Failure(Action<IRunOutcome> action)
            {
                if (Outres.IsFailed())
                {
                    action(Outres);
                }

                return this;
            }

            #endregion

            #region Is

            public IInstantMatchingState Is<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState Is<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched matched)
                {
                    action(matched);
                }

                return this;
            }

            #endregion

            #region Not

            public IInstantMatchingState Not<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState Not<TMatched>(Action<IRunOutcome> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    action(Outres);
                }

                return this;
            }

            #endregion

            #region Exact

            public IInstantMatchingState Exact<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState Exact<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    action((TMatched)Outres);
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public IInstantMatchingState Exact(Type matchedType, Action action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState Exact(Type matchedType, Action<IRunOutcome> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    action(Outres);
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public IInstantMatchingState AssignableTo<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState AssignableTo<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    action((TMatched)Outres);
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public IInstantMatchingState AssignableTo(Type matchedType, Action action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action();
                }

                return this;
            }

            public IInstantMatchingState AssignableTo(Type matchedType, Action<IRunOutcome> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    action(Outres);
                }

                return this;
            }

            #endregion

            #region CausedBy

            public IInstantMatchingState CausedBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return this;
            }

            public IInstantMatchingState CausedBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres);
                    }
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public IInstantMatchingState NotCauseBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action();
                    }
                }

                return this;
            }

            public IInstantMatchingState NotCauseBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        action(causedOutres);
                    }
                }

                return this;
            }

            #endregion
        }

        public readonly struct ExecutedReturningInstantMatchingState<TReturn> :
            IReturningInstantMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres { get; }
            public readonly TReturn? Return { get; }

            IRunOutcome IReturningInstantMatchingState<TReturn>.Outres => Outres;

            public ExecutedReturningInstantMatchingState(IRunOutcome outres, TReturn? result = default)
            {
                Outres = outres;
                Return = result;
            }

            public IReturningInstantMatchingState<TReturn> GetExecuted(IRunOutcome outres, TReturn? result = default)
                => new ExecutedReturningInstantMatchingState<TReturn>(outres, result);
        }

        public readonly struct PendingReturningInstantMatchingState<TReturn> :
            IReturningInstantMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres { get; }
            public readonly TReturn? Return { get; }

            IRunOutcome IReturningInstantMatchingState<TReturn>.Outres => Outres;

            public PendingReturningInstantMatchingState(IRunOutcome outres, TReturn? result = default)
            {
                Outres = outres;
                Return = result;
            }

            public IReturningInstantMatchingState<TReturn> GetExecuted(IRunOutcome outres, TReturn? result = default)
                => new ExecutedReturningInstantMatchingState<TReturn>(outres, result);
        }

        public readonly struct AlwaysPendingReturningInstantMatchingState<TReturn> :
            IReturningInstantMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres { get; }
            public readonly TReturn? Return { get; }

            IRunOutcome IReturningInstantMatchingState<TReturn>.Outres => Outres;

            public AlwaysPendingReturningInstantMatchingState(IRunOutcome outres, TReturn? result = default)
            {
                Outres = outres;
                Return = result;
            }

            public IReturningInstantMatchingState<TReturn> GetExecuted(IRunOutcome outres, TReturn? result = default)
                => new AlwaysPendingReturningInstantMatchingState<TReturn>(outres, result);
        }

        public interface IReturningInstantMatchingState<TReturn>
        {
            public IReturningInstantMatchingState<TReturn> GetExecuted(IRunOutcome outres, TReturn? result = default);

            internal IRunOutcome Outres { get; }
            public TReturn? Return { get; }

            internal bool CanExecute => this is ExecutedReturningInstantMatchingState<TReturn>;

            #region Success

            public IReturningInstantMatchingState<TReturn> Success(Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // New: accepts current Return as input and produces new Return
            public IReturningInstantMatchingState<TReturn> Success(Func<TReturn, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // Replaced: was Func<IRunOutcome, TReturn>, now Func<IRunOutcome, TReturn, TReturn>
            public IReturningInstantMatchingState<TReturn> Success(Func<IRunOutcome, TReturn, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var result = func(Outres, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Failure

            public IReturningInstantMatchingState<TReturn> Failure(Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // New: accepts current Return as input and produces new Return
            public IReturningInstantMatchingState<TReturn> Failure(Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // Replaced: was Func<IRunOutcome, TReturn>, now Func<IRunOutcome, TReturn, TReturn>
            public IReturningInstantMatchingState<TReturn> Failure(Func<IRunOutcome, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var result = func(Outres, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Is

            public IReturningInstantMatchingState<TReturn> Is<TMatched>(Func<TReturn> func)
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

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> Is<TMatched>(Func<TReturn?, TReturn> func)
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

            // New: includes both Outres and current Return
            public IReturningInstantMatchingState<TReturn> Is<TMatched>(Func<TMatched, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched matched)
                {
                    var result = func(matched, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Not

            public IReturningInstantMatchingState<TReturn> Not<TMatched>(Func<TReturn> func)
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

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> Not<TMatched>(Func<TReturn?, TReturn> func)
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

            // Replaced: was Func<IRunOutcome, TReturn>, now Func<IRunOutcome, TReturn, TReturn>
            public IReturningInstantMatchingState<TReturn> Not<TMatched>(Func<IRunOutcome, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var result = func(Outres, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Exact

            public IReturningInstantMatchingState<TReturn> Exact<TMatched>(Func<TReturn> func)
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

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> Exact<TMatched>(Func<TReturn?, TReturn> func)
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

            // New: includes both Outres and current Return
            public IReturningInstantMatchingState<TReturn> Exact<TMatched>(Func<TMatched, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var result = func((TMatched)Outres, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public IReturningInstantMatchingState<TReturn> Exact(Type matchedType, Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> Exact(Type matchedType, Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // Replaced: was Func<IRunOutcome, TReturn>, now Func<IRunOutcome, TReturn, TReturn>
            public IReturningInstantMatchingState<TReturn> Exact(Type matchedType, Func<IRunOutcome, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var result = func(Outres, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public IReturningInstantMatchingState<TReturn> AssignableTo<TMatched>(Func<TReturn> func)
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

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> AssignableTo<TMatched>(Func<TReturn?, TReturn> func)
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

            // New: includes both Outres and current Return
            public IReturningInstantMatchingState<TReturn> AssignableTo<TMatched>(Func<TMatched, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var result = func((TMatched)Outres, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public IReturningInstantMatchingState<TReturn> AssignableTo(Type matchedType, Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var result = func();
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> AssignableTo(Type matchedType, Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var result = func(Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            // Replaced: was Func<IRunOutcome, TReturn>, now Func<IRunOutcome, TReturn, TReturn>
            public IReturningInstantMatchingState<TReturn> AssignableTo(Type matchedType, Func<IRunOutcome, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var result = func(Outres, Return);
                    return GetExecuted(Outres, result);
                }

                return this;
            }

            #endregion

            #region CausedBy

            public IReturningInstantMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        var result = func();
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        var result = func(Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            // Replaced: was Func<IRunOutcome, TReturn>, now Func<IRunOutcome, TReturn, TReturn>
            public IReturningInstantMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<IRunOutcome, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (causedOutres.Cause.Equals(cause))
                    {
                        var result = func(causedOutres, Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public IReturningInstantMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        var result = func();
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            // New: accepts current Return as input
            public IReturningInstantMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        var result = func(Return);
                        return GetExecuted(Outres, result);
                    }
                }

                return this;
            }

            // Replaced: was Func<IRunOutcome, TReturn>, now Func<IRunOutcome, TReturn, TReturn>
            public IReturningInstantMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<IRunOutcome, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres)
                {
                    if (!causedOutres.Cause.Equals(cause))
                    {
                        var result = func(causedOutres, Return);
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
