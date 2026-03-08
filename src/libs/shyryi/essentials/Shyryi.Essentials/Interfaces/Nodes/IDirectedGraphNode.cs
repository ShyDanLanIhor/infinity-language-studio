namespace Shyryi.Essentials.Interfaces.Nodes;

public interface IDirectedGraphNode<TNode>
    where TNode : IDirectedGraphNode<TNode>
{
    IReadOnlyCollection<TNode> Incoming { get; }
    IReadOnlyCollection<TNode> Outgoing { get; }
}
