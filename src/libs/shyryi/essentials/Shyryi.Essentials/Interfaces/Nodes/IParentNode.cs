namespace Shyryi.Essentials.Interfaces.Nodes;

public interface IParentNode<TChild>
{
    ICollection<TChild> Children { get; }
}