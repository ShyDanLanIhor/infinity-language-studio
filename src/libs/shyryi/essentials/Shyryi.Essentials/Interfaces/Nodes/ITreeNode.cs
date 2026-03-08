namespace Shyryi.Essentials.Interfaces.Nodes;

public interface ITreeNode<TTree> :
    IParentNode<TTree>,
    IChildNode<TTree>
{
}
