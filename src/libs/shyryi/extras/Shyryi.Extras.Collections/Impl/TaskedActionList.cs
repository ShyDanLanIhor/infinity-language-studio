using Shyryi.Essentials.Entities.Collections;
using Shyryi.Essentials.Utils;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using TargetAction = System.Action;
using TargetFunc = System.Func<System.Threading.Tasks.Task>;

namespace Shyryi.Extras.Collections.Impl;

public class TaskedActionList :
    BasicIListDecorator<TaskedActionList.Item>,
    IList<TaskedActionList.Item>,
    IList,
    IReadOnlyList<TaskedActionList.Item>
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

    public TaskedActionList(TargetAction action)
    {
        Add(action);
    }

    public static TaskedActionList From(TargetAction action)
    {
        return new(action);
    }

    public TaskedActionList(TargetFunc action)
    {
        Add(action);
    }

    public static TaskedActionList From(TargetFunc func)
    {
        return new(func);
    }

    public TaskedActionList(Item item)
    {
        Add(item);
    }

    public static TaskedActionList From(Item item)
    {
        return new(item);
    }

    public TargetAction? ToActionOrDefault()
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

    public TargetAction[] GetActions()
    {
        var actions = DecoratedList.Select(item => item.Action)
                                   .ToNotNull().ToArray();

        return actions;
    }

    public TargetFunc[] GetFuncs()
    {
        var actions = DecoratedList.Select(item => item.Func)
                                   .ToNotNull().ToArray();

        return actions;
    }

    public void Add(TargetAction action)
    {
        var item = new Item(action);
        DecoratedList.Add(item);
    }

    public void Add(TargetFunc func)
    {
        var item = new Item(func);
        DecoratedList.Add(item);
    }

    public bool Remove(TargetAction action)
    {
        var removed = DecoratedList.RemoveAll(item => item.Action == action);

        return removed > 0;
    }

    public bool Remove(TargetFunc func)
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

    public void Invoke()
    {
        foreach (var item in DecoratedList)
        {
            item.Invoke();
        }
    }

    public void InvokeSync()
    {
        foreach (var item in DecoratedList)
        {
            item.InvokeSync();
        }
    }

    public async Task InvokeAsync()
    {
        foreach (var item in DecoratedList)
        {
            await item.InvokeAsync();
        }
    }

    public class Item
    {
        public Item(TargetAction action)
        {
            _action = action;
        }

        public static Item From(TargetAction action)
        {
            return new(action);
        }

        public Item(TargetFunc func)
        {
            _func = func;
        }

        public static Item From(TargetFunc func)
        {
            return new(func);
        }

        private TargetAction? _action;

        public TargetAction? Action
        {
            get => _action;
        }

        public TargetFunc? _func;

        public TargetFunc? Func
        {
            get => _func;
        }

        [MemberNotNullWhen(true, nameof(Action))]
        public bool IsSync => Action != null;

        [MemberNotNullWhen(true, nameof(Func))]
        public bool IsAsync => Func != null;

        public async void Invoke()
        {
            if (IsSync)
            {
                Action();
            }
            else if (IsAsync)
            {
                await InvokeFunc();
            }
            else
            {
                throw new InvalidOperationException("No delegate provided.");
            }
        }

        private async Task InvokeFunc()
        {
            if (Func == default)
            {
                return;
            }

            await Func.Invoke();
        }

        public void InvokeSync()
        {
            if (IsSync)
            {
                Action();
            }
            else if (IsAsync)
            {
                InvokeFunc().GetAwaiter().GetResult();
            }
            else
            {
                throw new InvalidOperationException("No delegate provided.");
            }
        }

        public async Task InvokeAsync()
        {
            if (IsAsync)
            {
                await Func();
            }
            else if (IsSync)
            {
                Action();
            }
            else
            {
                throw new InvalidOperationException("No delegate provided.");
            }
        }

        public static implicit operator Item(TargetAction action) => new(action);

        public static implicit operator Item(TargetFunc func) => new(func);
    }

    public static TaskedActionList operator +(TaskedActionList list, TargetAction action)
    {
        list.Add(action);
        return list;
    }

    public static TaskedActionList operator +(TaskedActionList list, TargetFunc func)
    {
        list.Add(func);
        return list;
    }

    public static TaskedActionList operator -(TaskedActionList list, TargetAction action)
    {
        list.Remove(action);
        return list;
    }

    public static TaskedActionList operator -(TaskedActionList list, TargetFunc func)
    {
        list.Remove(func);
        return list;
    }

    public static implicit operator TaskedActionList(TargetAction action) => new(action);

    public static implicit operator TaskedActionList(TargetFunc func) => new(func);
}
