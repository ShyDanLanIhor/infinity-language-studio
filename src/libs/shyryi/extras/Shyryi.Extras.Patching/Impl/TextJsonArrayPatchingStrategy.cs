using Shyryi.Extras.Patching.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Shyryi.Extras.Patching.Impl;

public sealed class TextJsonArrayPatchingStrategy :
    IArrayPatchingStrategy
{
    private readonly JsonSerializerOptions _serializerOptions;

    public TextJsonArrayPatchingStrategy(JsonSerializerOptions? options = null)
    {
        // The options are only read, so the caller's instance is used as is (see TextJsonObjectPatchingStrategy.Prepare).
        _serializerOptions = TextJsonObjectPatchingStrategy.Prepare(options);
    }

    public bool TryGetAsValues<TElement>(ArrayPatch.Context arrayPatchContext, [NotNullWhen(true)] out IEnumerable<TElement>? values)
    {
        if (arrayPatchContext is null) throw new ArgumentNullException(nameof(arrayPatchContext));

        values = default;

        var assumedElementType = typeof(TElement);

        if (assumedElementType != arrayPatchContext.ElementType) return false;

        values = arrayPatchContext.EnumerateJsonStringValues()
                                  .Select(ev => JsonSerializer.Deserialize<TElement>(ev, _serializerOptions)!);

        return true;
    }

    public bool TryGetAsObjectPatches<TElement>(ArrayPatch.Context arrayPatchContext, [NotNullWhen(true)] out IEnumerable<ObjectPatch<TElement>>? patches)
    {
        if (arrayPatchContext is null) throw new ArgumentNullException(nameof(arrayPatchContext));

        patches = default;

        var assumedElementType = typeof(TElement);
        if (!ObjectPatch.CanCreateFrom(assumedElementType)) return false;
        if (assumedElementType != arrayPatchContext.ElementType) return false;

        patches = EnumerateElements(arrayPatchContext).Select(element => ObjectPatch<TElement>.From(element, _serializerOptions));

        return true;
    }

    public bool TryGetArrayPatches<TElement, TInnerElement>(ArrayPatch.Context arrayPatchContext, [NotNullWhen(true)] out IEnumerable<ArrayPatch<TInnerElement>>? patches)
    {
        if (arrayPatchContext is null) throw new ArgumentNullException(nameof(arrayPatchContext));

        patches = default;

        var assumedElementType = typeof(TElement);
        if (!ArrayPatch.CanCreateFrom(assumedElementType)) return false;
        if (assumedElementType != arrayPatchContext.ElementType) return false;

        patches = EnumerateElements(arrayPatchContext).Select(element => ArrayPatch<TInnerElement>.From(element, _serializerOptions));

        return true;
    }

    private static IEnumerable<JsonElement> EnumerateElements(ArrayPatch.Context ctx)
    {
        foreach (var raw in ctx.EnumerateJsonStringValues())
        {
            using (var doc = JsonDocument.Parse(raw))
            {
                yield return doc.RootElement.Clone();
            }
        }
    }
}
