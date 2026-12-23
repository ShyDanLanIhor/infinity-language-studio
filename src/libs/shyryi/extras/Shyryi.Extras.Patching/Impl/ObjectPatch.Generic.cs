using Shyryi.Extras.Patching.Converters;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Shyryi.Extras.Patching.Impl;

[JsonConverter(typeof(ObjectPatchJsonConverter))]
public class ObjectPatch<TObject> :
    ObjectPatch
{
    public static ObjectPatch<TObject> From(JsonElement jsonElement, JsonSerializerOptions? serializerOptions = null, string[]? ignoredPropNames = null)
        => new ObjectPatch<TObject>(jsonElement, serializerOptions, ignoredPropNames);

    // A patch of the named properties of source, e.g. the properties changed in an edited copy.
    public static ObjectPatch<TObject> FromObject(TObject source, IEnumerable<string> propertyNames, JsonSerializerOptions? serializerOptions = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(propertyNames);

        var patchedNames = propertyNames.ToHashSet(StringComparer.Ordinal);
        var allNames = Context.GetPropertyInfos(typeof(TObject)).Select(property => property.Name).ToArray();

        var unknownNames = patchedNames.Except(allNames).ToArray();
        if (unknownNames.Length > 0)
        {
            throw new ArgumentException($"'{typeof(TObject).Name}' has no public properties {string.Join(", ", unknownNames.Select(name => $"'{name}'"))}.", nameof(propertyNames));
        }

        var options = TextJsonObjectPatchingStrategy.Prepare(serializerOptions);
        var jsonElement = JsonSerializer.SerializeToElement(source, (JsonTypeInfo<TObject>)options.GetTypeInfo(typeof(TObject)));

        return new ObjectPatch<TObject>(jsonElement, options, allNames.Where(name => !patchedNames.Contains(name)).ToArray());
    }

    protected ObjectPatch(JsonElement jsonElement, JsonSerializerOptions? serializerOptions = null, string[]? ignoredPropNames = null) :
        base(typeof(TObject), jsonElement, serializerOptions, ignoredPropNames)
    {
    }

    // Copies the patched properties onto target; the others keep their values. Nested objects and arrays are replaced whole.
    // Properties without a public setter are skipped, as System.Text.Json skips them when it deserializes.
    public void ApplyTo(TObject target)
    {
        ArgumentNullException.ThrowIfNull(target);

        if (!IsSpecified) return;

        var values = AsObject();

        foreach (var propertyName in GetPatchingPropertyNames())
        {
            var property = ObjContext.GetPropertyInfo(propertyName);
            if (property?.SetMethod is not { IsPublic: true }) continue;

            property.SetValue(target, property.GetValue(values));
        }
    }

    #region Getters

    #region Internal getters

    protected bool TryGetValueInternal<TPropertyValue>(Expression<Func<TObject, TPropertyValue>> propertyFunc, [NotNullWhen(true)] out TPropertyValue? value)
    {
        var propertyName = GetPropertyName(propertyFunc);

        if (!ObjPatchingStrategy.TryGetPropertyAsValue<TPropertyValue>(ObjContext, propertyName, out value)) return false;

        return true;
    }

    protected bool TryGetValuesInternal<TPropertyElementValue>(Expression<Func<TObject, IEnumerable<TPropertyElementValue>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<TPropertyElementValue>? values)
    {
        var propertyName = GetPropertyName(propertyFunc);

        if (!ObjPatchingStrategy.TryGetPropertyAsValues<TPropertyElementValue>(ObjContext, propertyName, out values)) return false;

        return true;
    }

    protected bool TryGetObjectPatchInternal<TPropertyValue>(Expression<Func<TObject, TPropertyValue>> propertyFunc, [NotNullWhen(true)] out ObjectPatch<TPropertyValue>? value)
    {
        var propertyName = GetPropertyName(propertyFunc);

        if (!ObjPatchingStrategy.TryGetPropertyAsObjectPatch<TPropertyValue>(ObjContext, propertyName, out value)) return false;
        return true;
    }

    protected bool TryGetArrayPatchInternal<TPropertyElementValue>(Expression<Func<TObject, IEnumerable<TPropertyElementValue>>> propertyFunc, [NotNullWhen(true)] out ArrayPatch<TPropertyElementValue>? value)
    {
        var propertyName = GetPropertyName(propertyFunc);

        if (!ObjPatchingStrategy.TryGetPropertyAsArrayPatch<TPropertyElementValue>(ObjContext, propertyName, out value)) return false;

        return true;
    }

    private static string GetPropertyName<TPropertyValue>(Expression<Func<TObject, TPropertyValue>> propertyFunc)
    {
        var memberExp = propertyFunc.Body as MemberExpression;
        if (memberExp is null) throw new ArgumentException("Expression must be a property access", nameof(propertyFunc));

        var propertyName = memberExp.Member.Name;

        return propertyName;
    }

    #endregion

    #region Primitive type getters

    // notnull

    public bool TryGetValue(Expression<Func<TObject, char>> propertyFunc, out char value) => TryGetValueInternal(propertyFunc, out value);

    // True when the patch carries the property; the value is null when the patch clears it.
    public bool TryGetValue(Expression<Func<TObject, string?>> propertyFunc, out string? value)
        => TryGetValueInternal<string?>(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, bool>> propertyFunc, out bool value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, byte>> propertyFunc, out byte value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, short>> propertyFunc, out short value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, ushort>> propertyFunc, out ushort value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, int>> propertyFunc, out int value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, uint>> propertyFunc, out uint value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, long>> propertyFunc, out long value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, ulong>> propertyFunc, out ulong value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, float>> propertyFunc, out float value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, double>> propertyFunc, out double value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, decimal>> propertyFunc, out decimal value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, Guid>> propertyFunc, out Guid value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, DateTime>> propertyFunc, out DateTime value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, TimeSpan>> propertyFunc, out TimeSpan value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, DateTimeOffset>> propertyFunc, out DateTimeOffset value) => TryGetValueInternal(propertyFunc, out value);

    // nullable

    public bool TryGetValue(Expression<Func<TObject, char?>> propertyFunc, [NotNullWhen(true)] out char? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, bool?>> propertyFunc, [NotNullWhen(true)] out bool? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, byte?>> propertyFunc, [NotNullWhen(true)] out byte? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, short?>> propertyFunc, [NotNullWhen(true)] out short? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, ushort?>> propertyFunc, [NotNullWhen(true)] out ushort? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, int?>> propertyFunc, [NotNullWhen(true)] out int? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, uint?>> propertyFunc, [NotNullWhen(true)] out uint? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, long?>> propertyFunc, [NotNullWhen(true)] out long? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, ulong?>> propertyFunc, [NotNullWhen(true)] out ulong? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, float?>> propertyFunc, [NotNullWhen(true)] out float? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, double?>> propertyFunc, [NotNullWhen(true)] out double? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, decimal?>> propertyFunc, [NotNullWhen(true)] out decimal? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, Guid?>> propertyFunc, [NotNullWhen(true)] out Guid? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, DateTime?>> propertyFunc, [NotNullWhen(true)] out DateTime? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, TimeSpan?>> propertyFunc, [NotNullWhen(true)] out TimeSpan? value) => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValue(Expression<Func<TObject, DateTimeOffset?>> propertyFunc, [NotNullWhen(true)] out DateTimeOffset? value) => TryGetValueInternal(propertyFunc, out value);

    #endregion

    #region Primitive type enumerable getters

    // notnull

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<char>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<char>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<string>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<string>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<bool>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<bool>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<byte>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<byte>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<short>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<short>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<ushort>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<ushort>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<int>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<int>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<uint>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<uint>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<long>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<long>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<ulong>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<ulong>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<float>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<float>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<double>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<double>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<decimal>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<decimal>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<Guid>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<Guid>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<DateTime>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<DateTime>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<TimeSpan>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<TimeSpan>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<DateTimeOffset>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<DateTimeOffset>? values) => TryGetValuesInternal(propertyFunc, out values);

    // nullable

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<char?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<char?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<bool?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<bool?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<byte?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<byte?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<short?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<short?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<ushort?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<ushort?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<int?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<int?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<uint?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<uint?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<long?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<long?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<ulong?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<ulong?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<float?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<float?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<double?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<double?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<decimal?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<decimal?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<Guid?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<Guid?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<DateTime?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<DateTime?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<TimeSpan?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<TimeSpan?>? values) => TryGetValuesInternal(propertyFunc, out values);

    public bool TryGetValues(Expression<Func<TObject, IEnumerable<DateTimeOffset?>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<DateTimeOffset?>? values) => TryGetValuesInternal(propertyFunc, out values);

    #endregion

    #region Object type getters

    public bool TryGetValue<TPropertyValue>(Expression<Func<TObject, TPropertyValue>> propertyFunc, out TPropertyValue value)
        where TPropertyValue : struct, Enum
        => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValues<TPropertyElementValue>(Expression<Func<TObject, IEnumerable<TPropertyElementValue>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<TPropertyElementValue>? value)
        where TPropertyElementValue : struct, Enum
        => TryGetValuesInternal(propertyFunc, out value);

    public bool TryGetValue<TPropertyValue>(Expression<Func<TObject, Nullable<TPropertyValue>>> propertyFunc, [NotNullWhen(true)] out Nullable<TPropertyValue> value)
        where TPropertyValue : struct, Enum
        => TryGetValueInternal(propertyFunc, out value);

    public bool TryGetValues<TPropertyElementValue>(Expression<Func<TObject, IEnumerable<Nullable<TPropertyElementValue>>>> propertyFunc, [NotNullWhen(true)] out IEnumerable<Nullable<TPropertyElementValue>>? value)
        where TPropertyElementValue : struct, Enum
        => TryGetValuesInternal(propertyFunc, out value);

    public bool TryGetPatch<TPropertyValue>(Expression<Func<TObject, TPropertyValue>> propertyFunc, out ObjectPatch<TPropertyValue>? value)
        where TPropertyValue : class
        => TryGetObjectPatchInternal(propertyFunc, out value);

    public bool TryGetArrayPatch<TPropertyElementValue>(Expression<Func<TObject, IEnumerable<TPropertyElementValue>>> propertyFunc, [NotNullWhen(true)] out ArrayPatch<TPropertyElementValue>? value)
        => TryGetArrayPatchInternal(propertyFunc, out value);

    #endregion

    #endregion
}