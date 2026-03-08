using Shyryi.Essentials.Interfaces.Nodes;

namespace Shyryi.Essentials.Utils.Nodes;

public static class TreeNodeUtil
{
    public static bool IsIsolated<TNode>(this TNode node)
        where TNode : ITreeNode<TNode>
        => node.IsRoot() && node.IsLeaf();

    public static IEnumerable<TNode> GetSiblings<TNode>(this TNode node)
        where TNode : ITreeNode<TNode>
    {
        if (node is null) throw new ArgumentNullException(nameof(node));

        if (node.IsRoot()) yield break;

        foreach (var sibling in node.Parent.Children)
        {
            if (node.Equals(sibling)) continue;

            yield return sibling;
        }
    }
}
