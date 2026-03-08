using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static partial class OutresMatchingUtil
{
    public static partial class RunOutcomeState
    {
        public readonly struct AsyncMatchingStartState
        {
            internal readonly IRunOutcome Outres;

            public AsyncMatchingStartState(IRunOutcome outres)
            {
                Outres = outres;
            }

            #region Returning

            public IReturningAsyncMatchingState<TResult> Returning<TResult>(bool executeOnce = false)
                => executeOnce
                 ? new PendingReturningAsyncMatchingState<TResult>(Outres)
                 : new AlwaysPendingReturningAsyncMatchingState<TResult>(Outres);

            public IReturningAsyncMatchingState<TResult> Returning<TResult>(TResult? result, bool executeOnce = false)
            {
                var asyncFunc = new AsyncFuncWithReturn<TResult>(_ => Task.FromResult(result!));
                var asyncFuncList = new List<IAsyncFunc<TResult>> { asyncFunc };

                return executeOnce
                     ? new PendingReturningAsyncMatchingState<TResult>(Outres, asyncFuncList)
                     : new AlwaysPendingReturningAsyncMatchingState<TResult>(Outres, asyncFuncList);
            }

            #endregion

            #region Success

            public IAsyncMatchingState Success(Func<Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.IsSuccessed())
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState Success(Func<IRunOutcome, Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.IsSuccessed())
                {
                    asyncActionList.Add(new AsyncActionWithOutcome(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region Failure

            public IAsyncMatchingState Failure(Func<Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.IsFailed())
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState Failure(Func<IRunOutcome, Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.IsFailed())
                {
                    asyncActionList.Add(new AsyncActionWithOutcome(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region Is

            public IAsyncMatchingState Is<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is TMatched)
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState Is<TMatched>(Func<TMatched, Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is TMatched)
                {
                    asyncActionList.Add(new AsyncActionWithMatchedOutcome<TMatched>(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region Not

            public IAsyncMatchingState Not<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is not TMatched)
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState Not<TMatched>(Func<IRunOutcome, Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is not TMatched)
                {
                    asyncActionList.Add(new AsyncActionWithOutcome(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region Exact

            public IAsyncMatchingState Exact<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType() == typeof(TMatched))
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState Exact<TMatched>(Func<TMatched, Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType() == typeof(TMatched))
                {
                    asyncActionList.Add(new AsyncActionWithMatchedOutcome<TMatched>(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region Exact By Type

            public IAsyncMatchingState Exact(Type matchedType, Func<Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType() == matchedType)
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState Exact(Type matchedType, Func<IRunOutcome, Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType() == matchedType)
                {
                    asyncActionList.Add(new AsyncActionWithOutcome(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region AssignableTo

            public IAsyncMatchingState AssignableTo<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState AssignableTo<TMatched>(Func<TMatched, Task> action)
                where TMatched : IRunOutcome
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    asyncActionList.Add(new AsyncActionWithMatchedOutcome<TMatched>(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region AssignableTo By Type

            public IAsyncMatchingState AssignableTo(Type matchedType, Func<Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState AssignableTo(Type matchedType, Func<IRunOutcome, Task> action)
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    asyncActionList.Add(new AsyncActionWithOutcome(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region CausedBy

            public IAsyncMatchingState CausedBy<TCause>(TCause cause, Func<Task> action)
                where TCause : Enum
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState CausedBy<TCause>(TCause cause, Func<IRunOutcome, Task> action)
                where TCause : Enum
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    asyncActionList.Add(new AsyncActionWithOutcome(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion

            #region NotCauseBy

            public IAsyncMatchingState NotCauseBy<TCause>(TCause cause, Func<Task> action)
                where TCause : Enum
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    asyncActionList.Add(new AsyncAction(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            public IAsyncMatchingState NotCauseBy<TCause>(TCause cause, Func<IRunOutcome, Task> action)
                where TCause : Enum
            {
                var asyncActionList = new List<IAsyncAction>();

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    asyncActionList.Add(new AsyncActionWithOutcome(action));
                }

                return new AsyncMatchingState(Outres, asyncActionList);
            }

            #endregion
        }

        #region Core Async Action / Func

        public interface IAsyncAction
        {
            Task InvokeAsync(IRunOutcome outcome);
        }

        private readonly struct AsyncAction : IAsyncAction
        {
            private readonly Func<Task> _action;

            public AsyncAction(Func<Task> action)
            {
                _action = action;
            }

            public Task InvokeAsync(IRunOutcome outcome)
                => _action();
        }

        private readonly struct AsyncActionWithOutcome : IAsyncAction
        {
            private readonly Func<IRunOutcome, Task> _action;

            public AsyncActionWithOutcome(Func<IRunOutcome, Task> action)
            {
                _action = action;
            }

            public Task InvokeAsync(IRunOutcome outcome)
                => _action(outcome);
        }

        private readonly struct AsyncActionWithMatchedOutcome<TMatched> : IAsyncAction
            where TMatched : IRunOutcome
        {
            private readonly Func<TMatched, Task> _action;

            public AsyncActionWithMatchedOutcome(Func<TMatched, Task> action)
            {
                _action = action;
            }

            public Task InvokeAsync(IRunOutcome outcome)
                => _action((TMatched)outcome);
        }

        public interface IAsyncFunc<TReturn>
        {
            Task<TReturn> InvokeAsync(IRunOutcome outcome, TReturn? returnValue);
        }

        private readonly struct AsyncFunc<TReturn> : IAsyncFunc<TReturn>
        {
            private readonly Func<Task<TReturn>> _func;

            public AsyncFunc(Func<Task<TReturn>> func)
            {
                _func = func;
            }

            public Task<TReturn> InvokeAsync(IRunOutcome outcome, TReturn? returnValue)
                => _func();
        }

        private readonly struct AsyncFuncWithReturn<TReturn> : IAsyncFunc<TReturn>
        {
            private readonly Func<TReturn?, Task<TReturn>> _func;

            public AsyncFuncWithReturn(Func<TReturn?, Task<TReturn>> func)
            {
                _func = func;
            }

            public Task<TReturn> InvokeAsync(IRunOutcome outcome, TReturn? returnValue)
                => _func(returnValue);
        }

        private readonly struct AsyncFuncWithOutcomeAndReturn<TReturn> : IAsyncFunc<TReturn>
        {
            private readonly Func<IRunOutcome, TReturn?, Task<TReturn>> _func;

            public AsyncFuncWithOutcomeAndReturn(Func<IRunOutcome, TReturn?, Task<TReturn>> func)
            {
                _func = func;
            }

            public Task<TReturn> InvokeAsync(IRunOutcome outcome, TReturn? returnValue)
                => _func(outcome, returnValue);
        }

        private readonly struct AsyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn> : IAsyncFunc<TReturn>
            where TMatched : IRunOutcome
        {
            private readonly Func<TMatched, TReturn?, Task<TReturn>> _func;

            public AsyncFuncWithMatchedOutcomeAndReturn(Func<TMatched, TReturn?, Task<TReturn>> func)
            {
                _func = func;
            }

            public Task<TReturn> InvokeAsync(IRunOutcome outcome, TReturn? returnValue)
                => _func((TMatched)outcome, returnValue);
        }

        #endregion

        #region Asyncly

        public readonly struct AsyncMatchingState : IAsyncMatchingState
        {
            internal readonly IRunOutcome Outres;
            internal readonly List<IAsyncAction> AsyncActions;

            IRunOutcome IAsyncMatchingState.Outres => Outres;
            List<IAsyncAction> IAsyncMatchingState.AsyncActions => AsyncActions;

            public AsyncMatchingState(IRunOutcome outres, List<IAsyncAction>? asyncActions = null)
            {
                Outres = outres;
                AsyncActions = asyncActions ?? new List<IAsyncAction>();
            }

            public Task ExecuteAsync()
            {
                return ExecuteInternalAsync();
            }

            private async Task ExecuteInternalAsync()
            {
                foreach (var asyncAction in AsyncActions)
                {
                    await asyncAction.InvokeAsync(Outres).ConfigureAwait(false);
                }
            }
        }

        public interface IAsyncMatchingState
        {
            internal IRunOutcome Outres { get; }
            internal List<IAsyncAction> AsyncActions { get; }

            #region Success

            public IAsyncMatchingState Success(Func<Task> action)
            {
                if (Outres.IsSuccessed())
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState Success(Func<IRunOutcome, Task> action)
            {
                if (Outres.IsSuccessed())
                {
                    AsyncActions.Add(new AsyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region Failure

            public IAsyncMatchingState Failure(Func<Task> action)
            {
                if (Outres.IsFailed())
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState Failure(Func<IRunOutcome, Task> action)
            {
                if (Outres.IsFailed())
                {
                    AsyncActions.Add(new AsyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region Is

            public IAsyncMatchingState Is<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched)
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState Is<TMatched>(Func<TMatched, Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres is TMatched matched)
                {
                    AsyncActions.Add(new AsyncActionWithMatchedOutcome<TMatched>(action));
                }

                return this;
            }

            #endregion

            #region Not

            public IAsyncMatchingState Not<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState Not<TMatched>(Func<IRunOutcome, Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres is not TMatched)
                {
                    AsyncActions.Add(new AsyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region Exact

            public IAsyncMatchingState Exact<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState Exact<TMatched>(Func<TMatched, Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType() == typeof(TMatched))
                {
                    AsyncActions.Add(new AsyncActionWithMatchedOutcome<TMatched>(action));
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public IAsyncMatchingState Exact(Type matchedType, Func<Task> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState Exact(Type matchedType, Func<IRunOutcome, Task> action)
            {
                if (Outres.GetType() == matchedType)
                {
                    AsyncActions.Add(new AsyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public IAsyncMatchingState AssignableTo<TMatched>(Func<Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState AssignableTo<TMatched>(Func<TMatched, Task> action)
                where TMatched : IRunOutcome
            {
                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    AsyncActions.Add(new AsyncActionWithMatchedOutcome<TMatched>(action));
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public IAsyncMatchingState AssignableTo(Type matchedType, Func<Task> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState AssignableTo(Type matchedType, Func<IRunOutcome, Task> action)
            {
                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    AsyncActions.Add(new AsyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region CausedBy

            public IAsyncMatchingState CausedBy<TCause>(TCause cause, Func<Task> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState CausedBy<TCause>(TCause cause, Func<IRunOutcome, Task> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    AsyncActions.Add(new AsyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public IAsyncMatchingState NotCauseBy<TCause>(TCause cause, Func<Task> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    AsyncActions.Add(new AsyncAction(action));
                }

                return this;
            }

            public IAsyncMatchingState NotCauseBy<TCause>(TCause cause, Func<IRunOutcome, Task> action)
                where TCause : Enum
            {
                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    AsyncActions.Add(new AsyncActionWithOutcome(action));
                }

                return this;
            }

            #endregion
        }

        public readonly struct ExecutedReturningAsyncMatchingState<TReturn> :
            IReturningAsyncMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres;
            internal List<IAsyncFunc<TReturn>> AsyncFuncs { get; }

            IRunOutcome IReturningAsyncMatchingState<TReturn>.Outres => Outres;
            List<IAsyncFunc<TReturn>> IReturningAsyncMatchingState<TReturn>.AsyncFuncs => AsyncFuncs;

            public ExecutedReturningAsyncMatchingState(IRunOutcome outres, List<IAsyncFunc<TReturn>>? asyncFuncs = null)
            {
                Outres = outres;
                AsyncFuncs = asyncFuncs ?? new List<IAsyncFunc<TReturn>> { new AsyncFunc<TReturn>(() => Task.FromResult(default(TReturn)!)) };
            }

            public IReturningAsyncMatchingState<TReturn> GetExecuted(IAsyncFunc<TReturn> asyncFunc)
            {
                AsyncFuncs.Add(asyncFunc);
                return new ExecutedReturningAsyncMatchingState<TReturn>(Outres, AsyncFuncs);
            }
        }

        public readonly struct PendingReturningAsyncMatchingState<TReturn> :
            IReturningAsyncMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres;
            internal List<IAsyncFunc<TReturn>> AsyncFuncs { get; }

            IRunOutcome IReturningAsyncMatchingState<TReturn>.Outres => Outres;
            List<IAsyncFunc<TReturn>> IReturningAsyncMatchingState<TReturn>.AsyncFuncs => AsyncFuncs;

            public PendingReturningAsyncMatchingState(IRunOutcome outres, List<IAsyncFunc<TReturn>>? asyncFuncs = null)
            {
                Outres = outres;
                AsyncFuncs = asyncFuncs ?? new List<IAsyncFunc<TReturn>> { new AsyncFunc<TReturn>(() => Task.FromResult(default(TReturn)!)) };
            }

            public IReturningAsyncMatchingState<TReturn> GetExecuted(IAsyncFunc<TReturn> asyncFunc)
            {
                AsyncFuncs.Add(asyncFunc);
                return new ExecutedReturningAsyncMatchingState<TReturn>(Outres, AsyncFuncs);
            }
        }

        public readonly struct AlwaysPendingReturningAsyncMatchingState<TReturn> :
            IReturningAsyncMatchingState<TReturn>
        {
            internal readonly IRunOutcome Outres;
            internal List<IAsyncFunc<TReturn>> AsyncFuncs { get; }

            IRunOutcome IReturningAsyncMatchingState<TReturn>.Outres => Outres;
            List<IAsyncFunc<TReturn>> IReturningAsyncMatchingState<TReturn>.AsyncFuncs => AsyncFuncs;

            public AlwaysPendingReturningAsyncMatchingState(IRunOutcome outres, List<IAsyncFunc<TReturn>>? asyncFuncs = null)
            {
                Outres = outres;
                AsyncFuncs = asyncFuncs ?? new List<IAsyncFunc<TReturn>> { new AsyncFunc<TReturn>(() => Task.FromResult(default(TReturn)!)) };
            }

            public IReturningAsyncMatchingState<TReturn> GetExecuted(IAsyncFunc<TReturn> asyncFunc)
            {
                AsyncFuncs.Add(asyncFunc);
                return new AlwaysPendingReturningAsyncMatchingState<TReturn>(Outres, AsyncFuncs);
            }
        }

        public interface IReturningAsyncMatchingState<TReturn>
        {
            public IReturningAsyncMatchingState<TReturn> GetExecuted(IAsyncFunc<TReturn> asyncFunc);

            internal IRunOutcome Outres { get; }
            internal List<IAsyncFunc<TReturn>> AsyncFuncs { get; }

            internal bool CanExecute => this is ExecutedReturningAsyncMatchingState<TReturn>;

            #region Success

            public IReturningAsyncMatchingState<TReturn> Success(Func<Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Success(Func<TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Success(Func<IRunOutcome, TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsSuccessed())
                {
                    var asyncFunc = new AsyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region Failure

            public IReturningAsyncMatchingState<TReturn> Failure(Func<Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Failure(Func<TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Failure(Func<IRunOutcome, TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.IsFailed())
                {
                    var asyncFunc = new AsyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region Is

            public IReturningAsyncMatchingState<TReturn> Is<TMatched>(Func<Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched)
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Is<TMatched>(Func<TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched)
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Is<TMatched>(Func<TMatched, TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is TMatched matched)
                {
                    var asyncFunc = new AsyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region Not

            public IReturningAsyncMatchingState<TReturn> Not<TMatched>(Func<Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Not<TMatched>(Func<TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Not<TMatched>(Func<IRunOutcome, TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres is not TMatched)
                {
                    var asyncFunc = new AsyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region Exact

            public IReturningAsyncMatchingState<TReturn> Exact<TMatched>(Func<Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Exact<TMatched>(Func<TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Exact<TMatched>(Func<TMatched, TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == typeof(TMatched))
                {
                    var asyncFunc = new AsyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region Exact By Type

            public IReturningAsyncMatchingState<TReturn> Exact(Type matchedType, Func<Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Exact(Type matchedType, Func<TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> Exact(Type matchedType, Func<IRunOutcome, TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType() == matchedType)
                {
                    var asyncFunc = new AsyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region AssignableTo

            public IReturningAsyncMatchingState<TReturn> AssignableTo<TMatched>(Func<Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> AssignableTo<TMatched>(Func<TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> AssignableTo<TMatched>(Func<TMatched, TReturn?, Task<TReturn>> func)
                where TMatched : IRunOutcome
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(typeof(TMatched)))
                {
                    var asyncFunc = new AsyncFuncWithMatchedOutcomeAndReturn<TMatched, TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region AssignableTo By Type

            public IReturningAsyncMatchingState<TReturn> AssignableTo(Type matchedType, Func<Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> AssignableTo(Type matchedType, Func<TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> AssignableTo(Type matchedType, Func<IRunOutcome, TReturn?, Task<TReturn>> func)
            {
                if (!CanExecute) return this;

                if (Outres.GetType().IsAssignableTo(matchedType))
                {
                    var asyncFunc = new AsyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region CausedBy

            public IReturningAsyncMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<Task<TReturn>> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<TReturn?, Task<TReturn>> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> CausedBy<TCause>(TCause cause, Func<IRunOutcome, TReturn?, Task<TReturn>> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && causedOutres.Cause.Equals(cause))
                {
                    var asyncFunc = new AsyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            #region NotCauseBy

            public IReturningAsyncMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<Task<TReturn>> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    var asyncFunc = new AsyncFunc<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<TReturn?, Task<TReturn>> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    var asyncFunc = new AsyncFuncWithReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            public IReturningAsyncMatchingState<TReturn> NotCauseBy<TCause>(TCause cause, Func<IRunOutcome, TReturn?, Task<TReturn>> func)
                where TCause : Enum
            {
                if (!CanExecute) return this;

                if (Outres is IRunCausedOutcome<TCause> causedOutres && !causedOutres.Cause.Equals(cause))
                {
                    var asyncFunc = new AsyncFuncWithOutcomeAndReturn<TReturn>(func);
                    return GetExecuted(asyncFunc);
                }

                return this;
            }

            #endregion

            public async Task<TReturn?> ReturnOrDefaultAsync()
            {
                var current = default(TReturn?);

                foreach (var asyncFunc in AsyncFuncs)
                {
                    current = await asyncFunc
                        .InvokeAsync(Outres, current)
                        .ConfigureAwait(false);
                }

                return current;
            }
        }

        #endregion
    }
}