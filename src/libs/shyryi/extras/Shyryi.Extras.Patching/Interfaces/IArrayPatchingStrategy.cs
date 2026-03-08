using Shyryi.Extras.Patching.Impl;
using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Extras.Patching.Interfaces;

public interface IArrayPatchingStrategy
{
    bool TryGetAsValues<TElement>(ArrayPatch.Context arrayPatchContext, [NotNullWhen(true)] out IEnumerable<TElement>? values);

    bool TryGetAsObjectPatches<TElement>(ArrayPatch.Context arrayPatchContext, [NotNullWhen(true)] out IEnumerable<ObjectPatch<TElement>>? patches);

    bool TryGetArrayPatches<TElement, TInnerElement>(ArrayPatch.Context arrayPatchContext, [NotNullWhen(true)] out IEnumerable<ArrayPatch<TInnerElement>>? patches);
}
