using Shyryi.Essentials.Interfaces.Nodes;

namespace Shyryi.Essentials.Utils.Nodes;

public readonly struct AncestorTraversalOptions
{
    public static AncestorTraversalOptions AllAncestors { get; } = new()
    {
        MinDepth = 1,
        MaxDepth = int.MaxValue,
    };

    public static AncestorTraversalOptions SelfAndAllAncestors { get; } = new()
    {
        MinDepth = 0,
        MaxDepth = int.MaxValue,
    };

    public static AncestorTraversalOptions SelfAndParent { get; } = new()
    {
        MinDepth = 0,
        MaxDepth = 1,
    };

    public AncestorTraversalOptions()
    {
    }

    public int MinDepth { get; init; } = 1;
    public int MaxDepth { get; init; } = int.MaxValue;

    internal bool IsSelfIncluded => MinDepth <= 0;

    internal bool IsDepthInRange(int depth) => depth >= MinDepth && depth <= MaxDepth;

    internal bool CanTraverseDeeper(int depth) => depth < MaxDepth;

    internal void ThrowIfInvalid()
    {
        if (MinDepth < 0)
            throw new ArgumentOutOfRangeException(nameof(MinDepth), $"{nameof(MinDepth)} cannot be negative.");
        if (MaxDepth < 0)
            throw new ArgumentOutOfRangeException(nameof(MaxDepth), $"{nameof(MaxDepth)} cannot be negative.");
        if (MaxDepth < MinDepth)
            throw new ArgumentOutOfRangeException(nameof(MaxDepth), $"{nameof(MaxDepth)} cannot be less than MinDepth.");
    }
}

public static class ChildNodeUtil
{
    public static int GetDepth<TParent>(this TParent child)
        where TParent : IChildNode<TParent>
    {
        if (child is null) throw new ArgumentNullException(nameof(child));

        int depth = 0;
        var current = child;

        while (!current.IsRoot())
        {
            current = current.Parent;
            depth++;
        }

        return depth;
    }

    public static TParent GetRoot<TParent>(this TParent child, out TParent root)
        where TParent : IChildNode<TParent>
    {
        if (child is null) throw new ArgumentNullException(nameof(child));

        root = child;

        while (!root.IsRoot())
        {
            root = root.Parent;
        }

        return root;
    }

    public static IEnumerable<TParent> GetAncestorsFromCurrent<TParent>(this TParent child, Func<TParent, bool>? predicate = null, AncestorTraversalOptions? options = null)
        where TParent : IChildNode<TParent>
    {
        if (child is null) throw new ArgumentNullException(nameof(child));

        var actualOptions = options ?? AncestorTraversalOptions.AllAncestors;

        actualOptions.ThrowIfInvalid();

        var current = child;

        if (actualOptions.IsSelfIncluded && (predicate?.Invoke(current) ?? true))
            yield return current;

        var depth = 0;
        while (actualOptions.CanTraverseDeeper(depth))
        {
            if (current.IsRoot()) yield break;

            current = current.Parent;

            depth++;

            if (!actualOptions.IsDepthInRange(depth)) continue;

            if (predicate?.Invoke(current) ?? true) yield return current;
        }
    }

    public static IEnumerable<TParent> GetAncestorsFromRoot<TParent>(this TParent child, Func<TParent, bool>? predicate = null, AncestorTraversalOptions? options = null)
        where TParent : IChildNode<TParent>
    {
        if (child is null) throw new ArgumentNullException(nameof(child));

        var actualOptions = options ?? AncestorTraversalOptions.AllAncestors;
        actualOptions.ThrowIfInvalid();

        return GetAncestorsFromRootRecursive(child, predicate, actualOptions, 0);
    }

    private static IEnumerable<TParent> GetAncestorsFromRootRecursive<TParent>(TParent child, Func<TParent, bool>? predicate, AncestorTraversalOptions options, int depth)
        where TParent : IChildNode<TParent>
    {
        if (child is null) throw new ArgumentNullException(nameof(child));

        if (child.Parent != null && options.CanTraverseDeeper(depth))
        {
            foreach (var ancestor in GetAncestorsFromRootRecursive(child.Parent, predicate, options, depth + 1))
                yield return ancestor;
        }

        if (options.IsDepthInRange(depth) && (predicate?.Invoke(child) ?? true))
            yield return child;
    }
}
