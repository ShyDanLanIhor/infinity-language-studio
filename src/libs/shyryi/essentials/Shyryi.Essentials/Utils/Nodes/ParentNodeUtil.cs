using Shyryi.Essentials.Interfaces.Nodes;

namespace Shyryi.Essentials.Utils.Nodes;

public readonly struct DescendantTraversalOptions
{
    public static DescendantTraversalOptions AllDescendants { get; } = new()
    {
        MinDepth = 1,
        MaxDepth = int.MaxValue,
    };

    public static DescendantTraversalOptions SelfAndAllDescendants { get; } = new()
    {
        MinDepth = 0,
        MaxDepth = int.MaxValue,
    };

    public static DescendantTraversalOptions SelfAndChildren { get; } = new()
    {
        MinDepth = 0,
        MaxDepth = 1,
    };

    public DescendantTraversalOptions()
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

public static class ParentNodeUtil
{
    public static bool IsLeaf<TChild>(this TChild parent)
        where TChild : IParentNode<TChild>
        => !parent.Children.Any();

    public static int GetHeight<TNode>(this TNode parent)
        where TNode : IParentNode<TNode>
    {
        if (parent is null) throw new ArgumentNullException(nameof(parent));

        if (parent.IsLeaf()) return 0;

        var maxChildHeight = 0;
        foreach (var child in parent.Children)
        {
            var childHeight = child.GetHeight();
            if (childHeight > maxChildHeight)
            {
                maxChildHeight = childHeight;
            }
        }

        return maxChildHeight + 1;
    }

    public static IEnumerable<TChild> GetLeaves<TChild>(this TChild parent, Func<TChild, bool>? predicate = null)
        where TChild : IParentNode<TChild>
    {
        if (parent is null) throw new ArgumentNullException(nameof(parent));

        if (parent.IsLeaf())
        {
            if (predicate?.Invoke(parent) ?? true)
                yield return parent;

            yield break;
        }

        foreach (var child in parent.Children)
        {
            foreach (var leaf in child.GetLeaves(predicate))
                yield return leaf;
        }
    }

    public static IEnumerable<TChild> GetDescendants<TChild>(this TChild parent, Func<TChild, bool>? predicate = null, DescendantTraversalOptions? options = null)
        where TChild : IParentNode<TChild>
    {
        if (parent is null) throw new ArgumentNullException(nameof(parent));

        var actualOptions = options ?? DescendantTraversalOptions.AllDescendants;

        actualOptions.ThrowIfInvalid();

        if (actualOptions.IsSelfIncluded && (predicate?.Invoke(parent) ?? true))
            yield return parent;

        var descendants = parent.GetDescendantsInternal(predicate, 1, actualOptions);
        foreach (var descendant in descendants) yield return descendant;
    }

    private static IEnumerable<TChild> GetDescendantsInternal<TChild>(this TChild parent, Func<TChild, bool>? predicate, int depth, DescendantTraversalOptions options)
        where TChild : IParentNode<TChild>
    {
        if (parent is null) throw new ArgumentNullException(nameof(parent));

        foreach (var child in parent.Children)
        {
            if (options.IsDepthInRange(depth) && (predicate?.Invoke(child) ?? true))
                yield return child;

            if (options.CanTraverseDeeper(depth))
            {
                var descendants = child.GetDescendantsInternal(predicate, depth + 1, options);
                foreach (var descendant in descendants) yield return descendant;
            }
        }
    }
}
