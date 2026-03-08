using Shyryi.Extras.Patching.Interfaces;
using System.Collections;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Shyryi.Extras.Patching.Impl;

public abstract class ArrayPatch
{
    public static bool CanCreateFrom(Type selfType)
    {
        if (selfType == typeof(string)) return false;

        if (!typeof(IEnumerable).IsAssignableFrom(selfType)) return false;

        return true;
    }

    protected IArrayPatchingStrategy ArrayPatchingStrategy { get; }

    protected Context ArrayContext { get; } = null!;

    [JsonIgnore]
    public bool IsUndefined { get; }

    [JsonIgnore]
    public bool IsNull { get; }

    [JsonIgnore]
    public bool IsSpecified => !IsUndefined && !IsNull;

    [JsonIgnore]
    public Type ElementType { get; }

    private ArrayPatch(Type elementType, IArrayPatchingStrategy arrayPatchingStrategy)
    {
        ElementType = elementType;

        ArrayPatchingStrategy = arrayPatchingStrategy;
    }

    private ArrayPatch(Type elementType, JsonElement jsonElement, IArrayPatchingStrategy arrayPatchingStrategy) :
        this(elementType, arrayPatchingStrategy)
    {
        if (jsonElement.ValueKind is JsonValueKind.Null)
        {
            IsNull = true;
            return;
        }

        if (jsonElement.ValueKind is JsonValueKind.Undefined)
        {
            IsUndefined = true;
            return;
        }

        if (jsonElement.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("Array patch can be only array JSON value");
        }

        ArrayContext = new Context(this, jsonElement);
    }

    protected ArrayPatch(Type elementType, JsonElement jsonElement, JsonSerializerOptions? serializerOptions = null) :
        this(elementType, jsonElement, new TextJsonArrayPatchingStrategy(serializerOptions))
    {
    }

    public class Context
    {
        private readonly ArrayPatch _arrayPatch;
        private readonly string[] _elementJsonValues;

        public Type ElementType => _arrayPatch.ElementType;

        public IEnumerable<string> EnumerateJsonStringValues() => _elementJsonValues;

        public Context(ArrayPatch arrayPatch, JsonElement? jsonElement = null)
        {
            _arrayPatch = arrayPatch;
            _elementJsonValues = jsonElement?.EnumerateArray().Select(je => je.GetRawText()).ToArray()
                              ?? Array.Empty<string>();
        }
    }
}
