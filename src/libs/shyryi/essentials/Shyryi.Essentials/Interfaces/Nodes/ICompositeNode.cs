namespace Shyryi.Essentials.Interfaces.Nodes;

public interface ICompositeNode<TTree, TElement> :
    ITreeNode<TTree>,
    IElementNode<TElement>
{
}
