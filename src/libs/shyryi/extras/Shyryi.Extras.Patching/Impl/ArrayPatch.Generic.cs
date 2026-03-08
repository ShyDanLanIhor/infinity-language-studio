using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Shyryi.Extras.Patching.Impl;

public class ArrayPatch<TElement> :
    ArrayPatch
{
    public static ArrayPatch<TElement> From(JsonElement jsonElement, JsonSerializerOptions? serializerOptions = null)
        => new ArrayPatch<TElement>(jsonElement, serializerOptions);

    protected ArrayPatch(JsonElement jsonElement, JsonSerializerOptions? serializerOptions = null) :
        base(typeof(TElement), jsonElement, serializerOptions)
    {
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    internal bool TryGetValuesInner([NotNullWhen(true)] out IEnumerable<TElement>? values)
        => ArrayPatchingStrategy.TryGetAsValues(ArrayContext, out values);

    [EditorBrowsable(EditorBrowsableState.Never)]
    internal bool TryGetObjectPatchesInner([NotNullWhen(true)] out IEnumerable<ObjectPatch<TElement>>? values)
        => ArrayPatchingStrategy.TryGetAsObjectPatches(ArrayContext, out values);

    [EditorBrowsable(EditorBrowsableState.Never)]
    internal bool TryGetArrayPatchesInner<TInnerElement>([NotNullWhen(true)] out IEnumerable<ArrayPatch<TInnerElement>>? values)
        => ArrayPatchingStrategy.TryGetArrayPatches<TElement, TInnerElement>(ArrayContext, out values);
}
