using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static partial class OutresMatchingUtil
{
    public static partial class RunOutcomeState
    {
        public interface ISyncAction
        {
            public void Invoke(IRunOutcome outcome);
        }

        private readonly struct SyncAction :
            ISyncAction
        {
            private readonly Action _action;

            public SyncAction(Action action)
            {
                _action = action;
            }

            public void Invoke(IRunOutcome outcome)
            {
                _action();
            }
        }

        private readonly struct SyncActionWithOutcome :
            ISyncAction
        {
            private readonly Action<IRunOutcome> _action;

            public SyncActionWithOutcome(Action<IRunOutcome> action)
            {
                _action = action;
            }

            public void Invoke(IRunOutcome outcome)
            {
                _action(outcome);
            }
        }

        private readonly struct SyncActionWithMatchedOutcome<TMatched> :
            ISyncAction
            where TMatched : IRunOutcome
        {
            private readonly Action<TMatched> _action;

            public SyncActionWithMatchedOutcome(Action<TMatched> action)
            {
                _action = action;
            }

            public void Invoke(IRunOutcome outcome)
            {
                _action((TMatched)outcome);
            }
        }

        public interface ISyncFunc<TReturn>
        {
            public TReturn Invoke(IRunOutcome outcome, TReturn? returnValue);
        }

        private readonly struct SyncFunc<TReturn> :
            ISyncFunc<TReturn>
        {
            private readonly Func<TReturn> _func;

            public SyncFunc(Func<TReturn> func)
            {
                _func = func;
            }

            public TReturn Invoke(IRunOutcome outcome, TReturn? returnValue)
            {
                return _func();
            }
        }

        private readonly struct SyncFuncWithReturn<TReturn> :
            ISyncFunc<TReturn>
        {
            private readonly Func<TReturn?, TReturn> _func;

            public SyncFuncWithReturn(Func<TReturn?, TReturn> func)
            {
                _func = func;
            }

            public TReturn Invoke(IRunOutcome outcome, TReturn? returnValue)
            {
                return _func(returnValue);
            }
        }

        private readonly struct SyncFuncWithOutcomeAndReturn<TReturn> :
            ISyncFunc<TReturn>
        {
            private readonly Func<IRunOutcome, TReturn?, TReturn> _func;

            public SyncFuncWithOutcomeAndReturn(Func<IRunOutcome, TReturn?, TReturn> func)
            {
                _func = func;
            }

            public TReturn Invoke(IRunOutcome outcome, TReturn? returnValue)
            {
                return _func(outcome, returnValue);
            }
        }

        private readonly struct SyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn> :
            ISyncFunc<TReturn>
            where TMatched : IRunOutcome
        {
            private readonly Func<TMatched, TReturn?, TReturn> _func;

            public SyncFuncWithMatchedOutcomeAndReturn(Func<TMatched, TReturn?, TReturn> func)
            {
                _func = func;
            }

            public TReturn Invoke(IRunOutcome outcome, TReturn? returnValue)
            {
                return _func((TMatched)outcome, returnValue);
            }
        }

        #region Syncly

        public struct SyncMatchingStartState
        {
            internal readonly IRunOutcome Outres { get; }

            public SyncMatchingStartState(IRunOutcome outres)
            {
                Outres = outres;
            }

            #region Returning

            public IReturningSyncMatchingState<TResult> Returning<TResult>(bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningSyncMatchingState<TResult>(Outres)
                 : new AlwaysPendingReturningSyncMatchingState<TResult>(Outres);

            public IReturningSyncMatchingState<TResult> Returning<TResult>(TResult? result, bool executeOnce = false)
            {
                var syncFunc = new SyncFuncWithReturn<TResult>(_ => result!);
                var syncFuncList = new List<ISyncFunc<TResult>> { syncFunc };

                return executeOnce
                     ? new PendingReturningSyncMatchingState<TResult>(Outres, syncFuncList)
                     : new AlwaysPendingReturningSyncMatchingState<TResult>(Outres, syncFuncList);
            }

            #endregion

            #region Success

            public ISyncMatchingState Success(Action action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.IsSuccessed())
                {
                    var syncAction = new SyncAction(action);
                    syncActionList.Add(syncAction);
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState Success(Action<IRunOutcome> action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.IsSuccessed())
                {
                    var syncAction = new SyncActionWithOutcome(action);
                    syncActionList.Add(syncAction);
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region Failure

            public ISyncMatchingState Failure(Action action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.IsFailed())
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState Failure(Action<IRunOutcome> action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.IsFailed())
                {
                    syncActionList.Add(new SyncActionWithOutcome(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region Is

            public ISyncMatchingState Is<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is TMatched)
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState Is<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is TMatched matched)
                {
                    syncActionList.Add(new SyncActionWithMatchedOutcome<TMatched>(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region Not

            public ISyncMatchingState Not<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is not TMatched)
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState Not<TMatched>(Action<IRunOutcome> action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is not TMatched)
                {
                    syncActionList.Add(new SyncActionWithOutcome(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region Exact

            public ISyncMatchingState Exact<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType() == typeof(TMatched))
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState Exact<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType() == typeof(TMatched))
                {
                    syncActionList.Add(new SyncActionWithMatchedOutcome<TMatched>(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region Exact By Type

            public ISyncMatchingState Exact(Type matchedType, Action action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType() == matchedType)
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState Exact(Type matchedType, Action<IRunOutcome> action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType() == matchedType)
                {
                    syncActionList.Add(new SyncActionWithOutcome(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region AssignableTo

            public ISyncMatchingState AssignableTo<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState AssignableTo<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    syncActionList.Add(new SyncActionWithMatchedOutcome<TMatched>(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region AssignableTo By Type

            public ISyncMatchingState AssignableTo(Type matchedType, Action action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState AssignableTo(Type matchedType, Action<IRunOutcome> action)
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    syncActionList.Add(new SyncActionWithOutcome(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region CausedBy

            public ISyncMatchingState CausedBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState CausedBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    syncActionList.Add(new SyncActionWithOutcome(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion

            #region NotCauseBy

            public ISyncMatchingState NotCauseBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    syncActionList.Add(new SyncAction(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            public ISyncMatchingState NotCauseBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                var syncActionList = new List<ISyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    syncActionList.Add(new SyncActionWithOutcome(action));
                }

                return new SyncMatchingState(Outres, syncActionList);
            }

            #endregion
        }

        public readonly struct SyncMatchingState :
            ISyncMatchingState
        {
            internal readonly IRunOutcome Outres { get; }

            internal readonly List<ISyncAction> SyncActions;

            IRunOutcome ISyncMatchingState.Outres => Outres;
            List<ISyncAction> ISyncMatchingState.SyncActions => SyncActions;

            public SyncMatchingState(IRunOutcome outres, List<ISyncAction>? syncActions = null)
            {
                Outres = outres;
                SyncActions = syncActions ?? new List<ISyncAction>();
            }
        }

        public interface ISyncMatchingState
        {
            internal IRunOutcome Outres { get; }
            internal List<ISyncAction> SyncActions { get; }

            #region Success

            public ISyncMatchingState Success(Action action)
            {
                if (Outres.IsSuccessed())
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState Success(Action<IRunOutcome> action)
            {
                if (Outres.IsSuccessed())
                {
                    SyncActions.Add(new SyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region Failure

            public ISyncMatchingState Failure(Action action)
            {
                if (Outres.IsFailed())
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState Failure(Action<IRunOutcome> action)
            {
                if (Outres.IsFailed())
                {
                    SyncActions.Add(new SyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region Is

            public ISyncMatchingState Is<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState Is<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched matched)
                {
                    SyncActions.Add(new SyncActionWithMatchedOutcome<TMatched>(action));
                }

                return this;
            }

            #endregion

            #region Not

            public ISyncMatchingState Not<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState Not<TMatched>(Action<IRunOutcome> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    SyncActions.Add(new SyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region Exact

            public ISyncMatchingState Exact<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState Exact<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    SyncActions.Add(new SyncActionWithMatchedOutcome<TMatched>(action));
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public ISyncMatchingState Exact(Type matchedType, Action action)
            {
                if (Outres.GetType() == matchedType)
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState Exact(Type matchedType, Action<IRunOutcome> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    SyncActions.Add(new SyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public ISyncMatchingState AssignableTo<TMatched>(Action action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState AssignableTo<TMatched>(Action<TMatched> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    SyncActions.Add(new SyncActionWithMatchedOutcome<TMatched>(action));
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public ISyncMatchingState AssignableTo(Type matchedType, Action action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState AssignableTo(Type matchedType, Action<IRunOutcome> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    SyncActions.Add(new SyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region CausedBy

            public ISyncMatchingState CausedBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState CausedBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    SyncActions.Add(new SyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public ISyncMatchingState NotCauseBy<TCause>(TCause cause, Action action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    SyncActions.Add(new SyncAction(action));
                }

                return this;
            }

            public ISyncMatchingState NotCauseBy<TCause>(TCause cause, Action<IRunOutcome> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    SyncActions.Add(new SyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            public void Execute()
            {
                foreach (var syncAction in SyncActions)
                {
                    syncAction.Invoke(Outres);
                }
            }
        }

        public readonly struct ExecutedReturningSyncMatchingState<TReturn> :
            IReturningSyncMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres { get; }
            internal List<ISyncFunc<TReturn>> SyncFuncs { get; }

            IRunOutcome IReturningSyncMatchingState<TReturn>.Outres => Outres;
            List<ISyncFunc<TReturn>> IReturningSyncMatchingState<TReturn>.SyncFuncs => SyncFuncs;

            public ExecutedReturningSyncMatchingState(IRunOutcome outres, List<ISyncFunc<TReturn>>? syncFuncs = null)
            {
                Outres = outres;
                SyncFuncs = syncFuncs ?? new List<ISyncFunc<TReturn>>() { new SyncFunc<TReturn>(() => default(TReturn)!) };
            }

            public IReturningSyncMatchingState<TReturn> GetExecuted(ISyncFunc<TReturn> syncFunc)
            {
                SyncFuncs.Add(syncFunc);
                return new ExecutedReturningSyncMatchingState<TReturn>(Outres, SyncFuncs);
            }
        }

        public readonly struct PendingReturningSyncMatchingState<TReturn> :
            IReturningSyncMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres { get; }
            internal List<ISyncFunc<TReturn>> SyncFuncs { get; }

            IRunOutcome IReturningSyncMatchingState<TReturn>.Outres => Outres;
            List<ISyncFunc<TReturn>> IReturningSyncMatchingState<TReturn>.SyncFuncs => SyncFuncs;

            public PendingReturningSyncMatchingState(IRunOutcome outres, List<ISyncFunc<TReturn>>? syncFuncs = null)
            {
                Outres = outres;
                SyncFuncs = syncFuncs ?? new List<ISyncFunc<TReturn>>() { new SyncFunc<TReturn>(() => default(TReturn)!) };
            }

            public IReturningSyncMatchingState<TReturn> GetExecuted(ISyncFunc<TReturn> syncFunc)
            {
                SyncFuncs.Add(syncFunc);
                return new ExecutedReturningSyncMatchingState<TReturn>(Outres, SyncFuncs);
            }
        }

        public readonly struct AlwaysPendingReturningSyncMatchingState<TReturn> :
            IReturningSyncMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres { get; }
            internal List<ISyncFunc<TReturn>> SyncFuncs { get; }

            IRunOutcome IReturningSyncMatchingState<TReturn>.Outres => Outres;
            List<ISyncFunc<TReturn>> IReturningSyncMatchingState<TReturn>.SyncFuncs => SyncFuncs;

            public AlwaysPendingReturningSyncMatchingState(IRunOutcome outres, List<ISyncFunc<TReturn>>? syncFuncs = null)
            {
                Outres = outres;
                SyncFuncs = syncFuncs ?? new List<ISyncFunc<TReturn>>() { new SyncFunc<TReturn>(() => default(TReturn)!) };
            }

            public IReturningSyncMatchingState<TReturn> GetExecuted(ISyncFunc<TReturn> syncFunc)
            {
                SyncFuncs.Add(syncFunc);
                return new AlwaysPendingReturningSyncMatchingState<TReturn>(Outres, SyncFuncs);
            }
        }

        public interface IReturningSyncMatchingState<TReturn>
        {
            public IReturningSyncMatchingState<TReturn> GetExecuted(ISyncFunc<TReturn> syncFunc);

            internal IRunOutcome Outres { get; }
            internal List<ISyncFunc<TReturn>> SyncFuncs { get; }

            internal bool CanExecute => this is ExecutedReturningSyncMatchingState<TReturn>;

            #region Success

            public IReturningSyncMatchingState<TReturn> Success(Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Success(Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Success(Func<IRunOutcome, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var syncFunc = new SyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region Failure

            public IReturningSyncMatchingState<TReturn> Failure(Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Failure(Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Failure(Func<IRunOutcome, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var syncFunc = new SyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region Is

            public IReturningSyncMatchingState<TReturn> Is<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched)
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Is<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched)
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Is<TMatched>(Func<TMatched, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched matched)
                {
                    var syncFunc = new SyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region Not

            public IReturningSyncMatchingState<TReturn> Not<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Not<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Not<TMatched>(Func<IRunOutcome, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var syncFunc = new SyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region Exact

            public IReturningSyncMatchingState<TReturn> Exact<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Exact<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Exact<TMatched>(Func<TMatched, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var syncFunc = new SyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public IReturningSyncMatchingState<TReturn> Exact(Type matchedType, Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Exact(Type matchedType, Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> Exact(Type matchedType, Func<IRunOutcome, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var syncFunc = new SyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public IReturningSyncMatchingState<TReturn> AssignableTo<TMatched>(Func<TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> AssignableTo<TMatched>(Func<TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> AssignableTo<TMatched>(Func<TMatched, TReturn?, TReturn> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var syncFunc = new SyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public IReturningSyncMatchingState<TReturn> AssignableTo(Type matchedType, Func<TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> AssignableTo(Type matchedType, Func<TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> AssignableTo(Type matchedType, Func<IRunOutcome, TReturn?, TReturn> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var syncFunc = new SyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region CausedBy

            public IReturningSyncMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<IRunOutcome, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    var syncFunc = new SyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public IReturningSyncMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    var syncFunc = new SyncFunc<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    var syncFunc = new SyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public IReturningSyncMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<IRunOutcome, TReturn?, TReturn> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    var syncFunc = new SyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(syncFunc);
                }

                return this;
            }

            public TReturn? ReturnOrDefault()
            {
                var defaultValue = default(TReturn?);

                foreach (var syncFunc in SyncFuncs)
                {
                    defaultValue = syncFunc.Invoke(Outres, defaultValue);
                }

                return defaultValue;
            }

            #endregion
        }

        #endregion
    }
}

