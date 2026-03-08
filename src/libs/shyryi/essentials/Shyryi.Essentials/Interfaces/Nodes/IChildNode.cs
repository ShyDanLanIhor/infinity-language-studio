using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Essentials.Interfaces.Nodes;

public interface IChildNode<TParent>
{
    TParent? Parent { get; }

    [MemberNotNullWhen(false, nameof(Parent))]
    bool IsRoot() => Parent is null;
}