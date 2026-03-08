using Shyryi.Essentials.Entities.Collections;
using Shyryi.Essentials.Utils;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Extras.Collections.Impl;

public class TaskedActionList<T1> :
    BasicIListDecorator<TaskedActionList<T1>.Item>,
    IList<TaskedActionList<T1>.Item>,
    IList,
    IReadOnlyList<TaskedActionList<T1>.Item>
{
    public bool AllActions => DecoratedList.All(item => item.Func == default);

    public bool HasActions => DecoratedList.Any(item => item.Action != default);

    public bool AllFuncs => DecoratedList.All(item => item.Action == null);

    public bool HasFuncs => DecoratedList.Any(item => item.Func != null);

    public bool IsSync => DecoratedList.All(item => item.IsSync);

    public bool IsAsync => DecoratedList.Any(item => item.IsAsync);

    public TaskedActionList()
    {
    }

    public TaskedActionList(Action<T1> action)
    {
        Add(action);
    }

    public static TaskedActionList<T1> From(Action<T1> action)
    {
        return new(action);
    }

    public TaskedActionList(Func<T1, Task> action)
    {
        Add(action);
    }

    public static TaskedActionList<T1> From(Func<T1, Task> func)
    {
        return new(func);
    }

    public TaskedActionList(Item item)
    {
        Add(item);
    }

    public static TaskedActionList<T1> From(Item item)
    {
        return new(item);
    }

    public Action<T1>? ToActionOrDefault()
    {
        if (!AllActions)
        {
            return default;
        }

        var actions = GetActions();

        var firstAction = actions.FirstOrDefault();

        if (firstAction == default)
        {
            return firstAction;
        }

        for (int index = 1; index < actions.Length; index++)
        {
            firstAction += actions[index];
        }

        return firstAction;
    }

    public Action<T1>[] GetActions()
    {
        var actions = DecoratedList.Select(item => item.Action)
                                   .ToNotNull().ToArray();

        return actions;
    }

    public Func<T1, Task>[] GetFuncs()
    {
        var actions = DecoratedList.Select(item => item.Func)
                                   .ToNotNull().ToArray();

        return actions;
    }

    public void Add(Action<T1> action)
    {
        var item = new Item(action);
        DecoratedList.Add(item);
    }

    public void Add(Func<T1, Task> func)
    {
        var item = new Item(func);
        DecoratedList.Add(item);
    }

    public bool Remove(Action<T1> action)
    {
        var removed = DecoratedList.RemoveAll(item => item.Action == action);

        return removed > 0;
    }

    public bool Remove(Func<T1, Task> func)
    {
        var removed = DecoratedList.RemoveAll(item => item.Func == func);

        return removed > 0;
    }

    public override bool Remove(Item targetItem)
    {
        var removed = DecoratedList.RemoveAll(item => item.Action == targetItem.Action
                                                   || item.Func == targetItem.Func);

        return removed > 0;
    }

    public void Invoke(T1 t1)
    {
        foreach (var item in DecoratedList)
        {
            item.Invoke(t1);
        }
    }

    public void InvokeSync(T1 t1)
    {
        foreach (var item in DecoratedList)
        {
            item.InvokeSync(t1);
        }
    }

    public async Task InvokeAsync(T1 t1)
    {
        foreach (var item in DecoratedList)
        {
            await item.InvokeAsync(t1);
        }
    }

    public class Item
    {
        public Item(Action<T1> action)
        {
            _action = action;
        }

        public static Item From(Action<T1> action)
        {
            return new(action);
        }

        public Item(Func<T1, Task> func)
        {
            _func = func;
        }

        public static Item From(Func<T1, Task> func)
        {
            return new(func);
        }

        private Action<T1>? _action;

        public Action<T1>? Action
        {
            get => _action;
        }

        public Func<T1, Task>? _func;

        public Func<T1, Task>? Func
        {
            get => _func;
        }

        [MemberNotNullWhen(true, nameof(Action))]
        public bool IsSync => Action != null;

        [MemberNotNullWhen(true, nameof(Func))]
        public bool IsAsync => Func != null;

        public async void Invoke(T1 t1)
        {
            if (IsSync)
            {
                Action(t1);
            }
            else if (IsAsync)
            {
                await InvokeFunc(t1);
            }
            else
            {
                throw new InvalidOperationException("No delegate provided.");
            }
        }

        private async Task InvokeFunc(T1 t1)
        {
            if (Func == default)
            {
                return;
            }

            await Func.Invoke(t1);
        }

        public void InvokeSync(T1 t1)
        {
            if (IsSync)
            {
                Action(t1);
            }
            else if (IsAsync)
            {
                InvokeFunc(t1).GetAwaiter().GetResult();
            }
            else
            {
                throw new InvalidOperationException("No delegate provided.");
            }
        }

        public async Task InvokeAsync(T1 t1)
        {
            if (IsAsync)
            {
                await Func(t1);
            }
            else if (IsSync)
            {
                Action(t1);
            }
            else
            {
                throw new InvalidOperationException("No delegate provided.");
            }
        }

        public static implicit operator Item(Action<T1> action) => new(action);

        public static implicit operator Item(Func<T1, Task> func) => new(func);
    }

    public static TaskedActionList<T1> operator +(TaskedActionList<T1> list, Action<T1> action)
    {
        list.Add(action);
        return list;
    }

    public static TaskedActionList<T1> operator +(TaskedActionList<T1> list, Func<T1, Task> func)
    {
        list.Add(func);
        return list;
    }

    public static TaskedActionList<T1> operator -(TaskedActionList<T1> list, Action<T1> action)
    {
        list.Remove(action);
        return list;
    }

    public static TaskedActionList<T1> operator -(TaskedActionList<T1> list, Func<T1, Task> func)
    {
        list.Remove(func);
        return list;
    }

    public static implicit operator TaskedActionList<T1>(Action<T1> action) => new(action);

    public static implicit operator TaskedActionList<T1>(Func<T1, Task> func) => new(func);
}
