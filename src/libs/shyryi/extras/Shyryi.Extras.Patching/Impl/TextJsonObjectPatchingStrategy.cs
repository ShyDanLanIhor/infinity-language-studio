using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.Patching.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Shyryi.Extras.Patching.Impl;

public sealed class TextJsonObjectPatchingStrategy :
    IObjectPatchingStrategy
{
    private readonly struct JsonSerializerOptionsKey
    {
        public JsonSerializerOptionsKey(Type declaringType, string jsonParamName)
        {
            DeclaringType = declaringType;
            JsonParamName = jsonParamName;
        }

        public Type DeclaringType { get; }
        public string JsonParamName { get; }

        public bool IsValid => DeclaringType != null
                            && JsonParamName.NotNullNorWhiteSpace();
    }

    private sealed class JsonSerializerOptionsKeyEqualityComparer :
        IEqualityComparer<JsonSerializerOptionsKey>
    {
        private readonly StringComparer _jsonParamNameComparer;

        public JsonSerializerOptionsKeyEqualityComparer(StringComparer nameComparer)
        {
            _jsonParamNameComparer = nameComparer ?? StringComparer.Ordinal;
        }

        public bool Equals(JsonSerializerOptionsKey x, JsonSerializerOptionsKey y)
            => EqualityComparer<Type>.Default.Equals(x.DeclaringType, y.DeclaringType)
            && _jsonParamNameComparer.Equals(x.JsonParamName, y.JsonParamName);

        public int GetHashCode(JsonSerializerOptionsKey obj)
        {
            unchecked
            {
                var typeHash = obj.DeclaringType.GetHashCode();
                var nameHash = _jsonParamNameComparer.GetHashCode(obj.JsonParamName);

                return typeHash ^ nameHash;
            }
        }
    }


    private readonly JsonSerializerOptions _serializerOptions;
    private readonly StringComparer _jsonParamNameComparer;
    private readonly Dictionary<Type, JsonTypeInfo> _typesByJsonInfo = new Dictionary<Type, JsonTypeInfo>();
    private readonly Dictionary<JsonSerializerOptionsKey, JsonSerializerOptions> _serializerOptionsByPropKey;

    private JsonTypeInfo GetOrCacheJsonTypeInfo(Type type)
    {
        if (_typesByJsonInfo.TryGetValue(type, out var jsonTypeInfo)) return jsonTypeInfo;

        var typeInfo = _serializerOptions.GetTypeInfo(type);
        _typesByJsonInfo.Add(type, typeInfo);

        return typeInfo;
    }

    private JsonSerializerOptions? GetOrCacheJsonSerializerOptions(Type declaringType, string jsonParamName)
    {
        var key = new JsonSerializerOptionsKey(declaringType, jsonParamName);
        if (!key.IsValid) return null;

        if (_serializerOptionsByPropKey.TryGetValue(key, out var options)) return options;

        var jsonTypeInfo = GetOrCacheJsonTypeInfo(declaringType);
        if (jsonTypeInfo is null) return null;

        var jsonPropInfo = jsonTypeInfo.Properties.FirstOrDefault(prop => _jsonParamNameComparer.Equals(prop.Name, jsonParamName));
        if (jsonPropInfo is null) return null;

        if (jsonPropInfo.CustomConverter is null)
        {
            options = _serializerOptions;
        }
        else
        {
            options = new JsonSerializerOptions(_serializerOptions);
            options.Converters.Add(jsonPropInfo.CustomConverter);
        }

        _serializerOptionsByPropKey.Add(key, options);
        return options;
    }

    // Shared, because System.Text.Json caches type metadata per options instance: a copy per patch would rebuild it for every request.
    private static readonly Lazy<JsonSerializerOptions> LazyDefaultSerializerOptions = new(() => Prepare(new JsonSerializerOptions()));

    internal static JsonSerializerOptions DefaultSerializerOptions => LazyDefaultSerializerOptions.Value;

    // The options are only read, so the caller's instance is used as is, locked the way JsonSerializer locks it on first use
    // (with the reflection resolver when none is set; apps without reflection pass options with their own resolver).
    internal static JsonSerializerOptions Prepare(JsonSerializerOptions? serializerOptions)
    {
        if (serializerOptions is null) return DefaultSerializerOptions;

        if (!serializerOptions.IsReadOnly) serializerOptions.MakeReadOnly(populateMissingResolver: true);

        return serializerOptions;
    }

    public TextJsonObjectPatchingStrategy(JsonSerializerOptions? serializerOptions = null)
    {
        _serializerOptions = Prepare(serializerOptions);

        _jsonParamNameComparer = _serializerOptions.PropertyNameCaseInsensitive
                               ? StringComparer.OrdinalIgnoreCase
                               : StringComparer.Ordinal;

        var keyComparer = new JsonSerializerOptionsKeyEqualityComparer(_jsonParamNameComparer);
        _serializerOptionsByPropKey = new Dictionary<JsonSerializerOptionsKey, JsonSerializerOptions>(keyComparer);
    }

    public string? GetJsonParameterName(ObjectPatch.Context objPatchContext, string propName)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));
        if (propName is null) throw new ArgumentNullException(nameof(propName));

        var propertyInfo = objPatchContext.GetPropertyInfo(propName);
        if (propertyInfo is null) return null;

        var typeInfo = GetOrCacheJsonTypeInfo(objPatchContext.ObjectType);
        if (typeInfo is null) return null;

        var jsonPropInfo = typeInfo.Properties.FirstOrDefault(jsonProp => jsonProp.AttributeProvider is PropertyInfo prop
                                                                       && prop.Name == propName);
        if (jsonPropInfo != null) return jsonPropInfo.Name;

        var jsonParamName = propertyInfo.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
                         ?? _serializerOptions.PropertyNamingPolicy?.ConvertName(propName)
                         ?? propName;

        return jsonParamName;
    }

    public bool TryGetAsJsonElement(ObjectPatch.Context objPatchContext, string propertyName, out JsonElement value)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));
        if (propertyName is null) throw new ArgumentNullException(nameof(propertyName));

        value = default;

        if (!objPatchContext.TryGetJsonValueByPropertyName(propertyName, out var raw)) return false;

        using (var doc = JsonDocument.Parse(raw))
        {
            value = doc.RootElement.Clone();
        }

        return true;
    }

    public bool TryGetPropertyAsValue<TPropertyValue>(ObjectPatch.Context objPatchContext, string propertyName, [NotNullWhen(true)] out TPropertyValue? value)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));
        if (propertyName is null) throw new ArgumentNullException(nameof(propertyName));

        value = default;

        var propertyInfo = objPatchContext.GetPropertyInfo(propertyName);
        if (propertyInfo is null) return false;

        var propertyValueType = typeof(TPropertyValue);
        if (propertyInfo.PropertyType != propertyValueType) return false;

        if (!objPatchContext.TryGetJsonValueByPropertyName(propertyName, out var jsonValue)) return false;
        if (!objPatchContext.TryGetJsonParameterNameByPropertyName(propertyName, out var jsonParamName)) return false;

        var options = GetOrCacheJsonSerializerOptions(objPatchContext.ObjectType, jsonParamName);
        if (options is null) return false;

        value = JsonSerializer.Deserialize<TPropertyValue>(jsonValue, options)!;

        return true;
    }

    public bool TryGetPropertyAsObjectPatch<TPropertyValue>(ObjectPatch.Context objPatchContext, string propertyName, [NotNullWhen(true)] out ObjectPatch<TPropertyValue>? value)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));
        if (propertyName is null) throw new ArgumentNullException(nameof(propertyName));

        value = default;

        if (!TryGetAsJsonElement(objPatchContext, propertyName, out var jsonElement)) return false;
        if (jsonElement.ValueKind != JsonValueKind.Object) return false;

        var propertyInfo = objPatchContext.GetPropertyInfo(propertyName);
        if (propertyInfo is null) return false;

        var propertyValueType = typeof(TPropertyValue);
        if (!ObjectPatch.CanCreateFrom(propertyValueType)) return false;
        if (propertyInfo.PropertyType != propertyValueType) return false;

        value = ObjectPatch<TPropertyValue>.From(jsonElement, _serializerOptions);

        return true;
    }

    public bool TryGetPropertyAsValues<TPropertyElementValue>(ObjectPatch.Context objPatchContext, string propertyName, [NotNullWhen(true)] out IEnumerable<TPropertyElementValue>? values)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));
        if (propertyName is null) throw new ArgumentNullException(nameof(propertyName));

        values = default;

        var propertyInfo = objPatchContext.GetPropertyInfo(propertyName);
        if (propertyInfo is null) return false;

        if (!TryGetEnumerableUnderlyingType(propertyInfo.PropertyType, out var propertyElementType)) return false;

        if (!TryGetAsJsonElement(objPatchContext, propertyName, out var objJsonElement)) return false;
        if (objJsonElement.ValueKind != JsonValueKind.Array) return false;

        var propertyElementValueType = typeof(TPropertyElementValue);
        if (propertyElementValueType != propertyElementType) return false;

        var raw = objJsonElement.GetRawText();
        values = JsonSerializer.Deserialize<IEnumerable<TPropertyElementValue>>(raw, _serializerOptions)!;

        return true;
    }

    public bool TryGetPropertyAsArrayPatch<TPropertyElementValue>(ObjectPatch.Context objPatchContext, string propertyName, [NotNullWhen(true)] out ArrayPatch<TPropertyElementValue>? value)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));
        if (propertyName is null) throw new ArgumentNullException(nameof(propertyName));

        value = default;

        if (!TryGetAsJsonElement(objPatchContext, propertyName, out var jsonElement)) return false;
        if (jsonElement.ValueKind != JsonValueKind.Array) return false;

        var propertyInfo = objPatchContext.GetPropertyInfo(propertyName);
        if (propertyInfo is null) return false;

        if (!TryGetEnumerableUnderlyingType(propertyInfo.PropertyType, out var propertyElementType)) return false;

        var propertyElementValueType = typeof(TPropertyElementValue);
        if (propertyElementValueType != propertyElementType) return false;

        value = ArrayPatch<TPropertyElementValue>.From(jsonElement, _serializerOptions);

        return true;
    }

    private bool TryGetEnumerableUnderlyingType(Type enumerableType, out Type? elementType)
    {
        elementType = null;

        if (enumerableType == typeof(string)) return false;

        if (enumerableType.IsArray)
        {
            elementType = enumerableType.GetElementType();
            return elementType != null;
        }

        if (!enumerableType.IsGenericType) return false;

        var candidates = enumerableType.GetInterfaces().AsEnumerable();
        if (enumerableType.IsInterface)
        {
            candidates = candidates.Append(enumerableType);
        }

        var iEnumerableType = candidates.FirstOrDefault(i => i.IsGenericType
                                                          && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));
        if (iEnumerableType is null) return false;

        var iEnumerableElementType = iEnumerableType.GetGenericArguments()[0];

        var args = enumerableType.GetGenericArguments();
        if (args.Length != 1 || args[0] != iEnumerableElementType) return false;

        elementType = iEnumerableElementType;
        return elementType != null;
    }

    public object AsObject(ObjectPatch.Context objPatchContext)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));

        var json = objPatchContext.AsRawJsonText();
        var obj = JsonSerializer.Deserialize(json, objPatchContext.ObjectType, _serializerOptions)!;

        return obj;
    }

    public ObjectPatch<TBase>? AsObjectPatchOfBase<TBase>(ObjectPatch.Context objPatchContext)
    {
        if (objPatchContext is null) throw new ArgumentNullException(nameof(objPatchContext));

        var obj = AsObject(objPatchContext);

        if (obj is TBase objBase)
        {
            var baseObjJsonElement = JsonSerializer.SerializeToElement(objBase, _serializerOptions);

            var baseObjProps = ObjectPatch.Context.GetPropertyInfos<TBase>();
            var baseObjPropNames = baseObjProps.Select(prop => prop.Name).Intersect(objPatchContext.GetPatchingPropertyNames()).ToArray();

            var ignoredPropNames = objPatchContext.GetNonPatchingPropertyNames(baseObjPropNames).ToArray();

            var baseObjPatch = ObjectPatch<TBase>.From(baseObjJsonElement, _serializerOptions, ignoredPropNames);

            return baseObjPatch;
        }

        return null;
    }
}