namespace Shyryi.Essentials.Interfaces.Nodes;

public interface IElementNode<TElement>
{
    ICollection<TElement> Elements { get; }
}
