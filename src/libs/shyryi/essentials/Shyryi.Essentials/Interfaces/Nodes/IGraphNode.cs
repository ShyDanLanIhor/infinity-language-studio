using System.Text;

namespace Shyryi.Essentials.Interfaces.Nodes;

public interface IGraphNode<TNode> :
    IDirectedGraphNode<TNode>
    where TNode : IGraphNode<TNode>
{
    IReadOnlyCollection<TNode> Neighbors { get; }
}
