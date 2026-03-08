using Shyryi.Essentials.Attributes;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.Patching.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Shyryi.Extras.Patching.Impl;

public abstract class ObjectPatch
{
    public static bool CanCreateFrom(Type objType)
    {
        if (!objType.IsClass && !objType.IsInterface) return false;

        return true;
    }

    protected IObjectPatchingStrategy ObjPatchingStrategy { get; }

    protected Context ObjContext { get; } = null!;

    [JsonIgnore]
    public bool IsUndefined { get; }

    [JsonIgnore]
    public bool IsNull { get; }

    [JsonIgnore]
    public bool IsSpecified => !IsUndefined && !IsNull;

    [JsonIgnore]
    public Type ObjectType { get; }

    private ObjectPatch(Type objType, IObjectPatchingStrategy objPatchingStrategy)
    {
        if (!CanCreateFrom(objType)) throw new InvalidOperationException("Cannot create object patch for type provided");

        ObjectType = objType;

        ObjPatchingStrategy = objPatchingStrategy;
    }

    protected ObjectPatch(Type objType, JsonSerializerOptions serializerOptions) :
        this(objType, new TextJsonObjectPatchingStrategy(serializerOptions))
    {
    }

    protected ObjectPatch(Type objType, JsonElement jsonElement, JsonSerializerOptions? serializerOptions = null, string[]? ignoredPropNames = null) :
        this(objType, new TextJsonObjectPatchingStrategy(serializerOptions))
    {
        if (jsonElement.ValueKind is JsonValueKind.Undefined)
        {
            IsUndefined = true;
            return;
        }

        if (jsonElement.ValueKind is JsonValueKind.Null)
        {
            IsNull = true;
            return;
        }

        if (jsonElement.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException("Object patch can be only object JSON value");
        }

        ObjContext = new Context(this, jsonElement, ObjPatchingStrategy, ignoredPropNames);
    }

    public IEnumerable<string> GetPatchingPropertyNames() => ObjContext.GetPatchingPropertyNames();

    public IEnumerable<string> GetNonPatchingPropertyNames() => ObjContext.GetNonPatchingPropertyNames();

    public object? AsObject() => ObjPatchingStrategy.AsObject(ObjContext);

    public ObjectPatch<TTarget>? AsObjectPatchOfBase<TTarget>()
        => ObjPatchingStrategy.AsObjectPatchOfBase<TTarget>(ObjContext);

    public string AsRawJsonText() => ObjContext.AsRawJsonText();

    public class Context
    {
        public static PropertyInfo[] GetPropertyInfos<T>() => GetPropertyInfos(typeof(T));

        public static PropertyInfo[] GetPropertyInfos(Type type) => type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        private readonly ObjectPatch _objectPatch;
        private readonly Dictionary<string, PropertyInfo> _propInfosByPropName = new Dictionary<string, PropertyInfo>();
        private readonly Dictionary<string, string> _propValuesByPropName = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _jsonParamNamesByPropName = new Dictionary<string, string>();

        public Type ObjectType => _objectPatch.ObjectType;

        public PropertyInfo[] GetSelfPropertyInfos() => GetPropertyInfos(ObjectType);

        public PropertyInfo? GetPropertyInfo(string propName)
        {
            if (_propInfosByPropName.TryGetValue(propName, out var propInfo)) return propInfo;

            propInfo = ObjectType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
            if (propInfo is null) return null;

            _propInfosByPropName.Add(propName, propInfo);
            return propInfo;
        }

        public bool TryGetJsonParameterNameByPropertyName(string propertyName, [NotNullWhen(true)] out string? jsonParamName)
            => _jsonParamNamesByPropName.TryGetValue(propertyName, out jsonParamName);

        public bool TryGetJsonValueByPropertyName(string propName, [NotNullWhen(true)] out string? jsonValue)
        {
            return _propValuesByPropName.TryGetValue(propName, out jsonValue);
        }

        public IEnumerable<string> GetPatchingPropertyNames() => _propValuesByPropName.Keys.AsEnumerable();

        public IEnumerable<string> GetNonPatchingPropertyNames(IEnumerable<string>? patchingPropNames = null)
        {
            if (patchingPropNames is null)
            {
                patchingPropNames = GetPatchingPropertyNames();
            }

            var objPropInfos = GetSelfPropertyInfos();
            var objPropNames = objPropInfos.Select(pi => pi.Name);

            var ignoredPropNames = objPropNames.Except(patchingPropNames).Distinct();
            return ignoredPropNames;
        }

        public string AsRawJsonText()
        {
            var propertyNames = GetPatchingPropertyNames().ToArray();

            using (var stream = new MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(stream))
                {
                    writer.WriteStartObject();

                    foreach (var pair in _propValuesByPropName)
                    {
                        if (!propertyNames.Contains(pair.Key)) continue;
                        if (!TryGetJsonParameterNameByPropertyName(pair.Key, out var originalPropertyName)) continue;
                        var originalValue = pair.Value;

                        writer.WritePropertyName(originalPropertyName);
                        writer.WriteRawValue(originalValue);
                    }

                    writer.WriteEndObject();
                }

                var bytes = stream.ToArray();
                var rawJson = Encoding.UTF8.GetString(bytes);

                return rawJson;
            }
        }

        public Context(ObjectPatch objectPatch, JsonElement jsonElement, IObjectPatchingStrategy strategy, string[]? ignoredPropNames = null)
        {
            if (ignoredPropNames is null)
            {
                ignoredPropNames = Array.Empty<string>();
            }

            _objectPatch = objectPatch;

            var jsonElementProps = jsonElement.EnumerateObject();

            var propInfos = GetSelfPropertyInfos();

            _propValuesByPropName = new Dictionary<string, string>(propInfos.Length);
            _jsonParamNamesByPropName = new Dictionary<string, string>(propInfos.Length);

            foreach (var propInfo in propInfos)
            {
                if (ignoredPropNames.Contains(propInfo.Name)) continue;

                var patchIgnoreAttr = propInfo.GetCustomAttribute<PatchIgnoreAttribute>();
                if (patchIgnoreAttr != null) continue;

                var jsonParamName = strategy.GetJsonParameterName(this, propInfo.Name);
                if (jsonParamName.IsNullOrWhiteSpace()) continue;

                _jsonParamNamesByPropName.Add(propInfo.Name, jsonParamName);

                var jsonElementProp = jsonElementProps.FirstOrDefault(jep => jep.NameEquals(jsonParamName));
                if (jsonElementProp.Value.ValueKind is JsonValueKind.Undefined) continue;

                _propValuesByPropName.Add(propInfo.Name, jsonElementProp.Value.GetRawText());
            }
        }
    }
}
