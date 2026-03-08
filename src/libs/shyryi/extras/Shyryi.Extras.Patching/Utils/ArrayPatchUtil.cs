using Shyryi.Extras.Patching.Impl;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Shyryi.Extras.Patching.Utils;

public static class ArrayPatchUtil
{
    #region Getters

    #region Primitive type getters

    // notnull
    public static bool TryGetValues(this ArrayPatch<char> arrayPatch, [NotNullWhen(true)] out IEnumerable<char>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<string> arrayPatch, [NotNullWhen(true)] out IEnumerable<string>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<bool> arrayPatch, [NotNullWhen(true)] out IEnumerable<bool>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<byte> arrayPatch, [NotNullWhen(true)] out IEnumerable<byte>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<short> arrayPatch, [NotNullWhen(true)] out IEnumerable<short>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<ushort> arrayPatch, [NotNullWhen(true)] out IEnumerable<ushort>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<int> arrayPatch, [NotNullWhen(true)] out IEnumerable<int>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<uint> arrayPatch, [NotNullWhen(true)] out IEnumerable<uint>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<long> arrayPatch, [NotNullWhen(true)] out IEnumerable<long>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<ulong> arrayPatch, [NotNullWhen(true)] out IEnumerable<ulong>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<float> arrayPatch, [NotNullWhen(true)] out IEnumerable<float>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<double> arrayPatch, [NotNullWhen(true)] out IEnumerable<double>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<decimal> arrayPatch, [NotNullWhen(true)] out IEnumerable<decimal>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<Guid> arrayPatch, [NotNullWhen(true)] out IEnumerable<Guid>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<DateTime> arrayPatch, [NotNullWhen(true)] out IEnumerable<DateTime>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<TimeSpan> arrayPatch, [NotNullWhen(true)] out IEnumerable<TimeSpan>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<DateTimeOffset> arrayPatch, [NotNullWhen(true)] out IEnumerable<DateTimeOffset>? values) => arrayPatch.TryGetValuesInner(out values);

    // nullable
    public static bool TryGetValues(this ArrayPatch<char?> arrayPatch, [NotNullWhen(true)] out IEnumerable<char?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<bool?> arrayPatch, [NotNullWhen(true)] out IEnumerable<bool?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<byte?> arrayPatch, [NotNullWhen(true)] out IEnumerable<byte?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<short?> arrayPatch, [NotNullWhen(true)] out IEnumerable<short?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<ushort?> arrayPatch, [NotNullWhen(true)] out IEnumerable<ushort?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<int?> arrayPatch, [NotNullWhen(true)] out IEnumerable<int?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<uint?> arrayPatch, [NotNullWhen(true)] out IEnumerable<uint?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<long?> arrayPatch, [NotNullWhen(true)] out IEnumerable<long?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<ulong?> arrayPatch, [NotNullWhen(true)] out IEnumerable<ulong?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<float?> arrayPatch, [NotNullWhen(true)] out IEnumerable<float?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<double?> arrayPatch, [NotNullWhen(true)] out IEnumerable<double?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<decimal?> arrayPatch, [NotNullWhen(true)] out IEnumerable<decimal?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<Guid?> arrayPatch, [NotNullWhen(true)] out IEnumerable<Guid?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<DateTime?> arrayPatch, [NotNullWhen(true)] out IEnumerable<DateTime?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<TimeSpan?> arrayPatch, [NotNullWhen(true)] out IEnumerable<TimeSpan?>? values) => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues(this ArrayPatch<DateTimeOffset?> arrayPatch, [NotNullWhen(true)] out IEnumerable<DateTimeOffset?>? values) => arrayPatch.TryGetValuesInner(out values);

    #endregion

    #region Object type getters

    public static bool TryGetValues<TElement>(this ArrayPatch<TElement> arrayPatch, [NotNullWhen(true)] out IEnumerable<TElement>? values)
        where TElement : struct, Enum
        => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetValues<TElement>(this ArrayPatch<Nullable<TElement>> arrayPatch, [NotNullWhen(true)] out IEnumerable<Nullable<TElement>>? values)
        where TElement : struct, Enum
        => arrayPatch.TryGetValuesInner(out values);

    public static bool TryGetObjectPatches<TElement>(this ArrayPatch<TElement> arrayPatch, [NotNullWhen(true)] out IEnumerable<ObjectPatch<TElement>>? patches)
        where TElement : class
        => arrayPatch.TryGetObjectPatchesInner(out patches);

    public static bool TryGetArrayPatches<TElement, TInnerElement>(this ArrayPatch<TElement> arrayPatch, Expression<Func<TElement, IEnumerable<TInnerElement>>> selector, [NotNullWhen(true)] out IEnumerable<ArrayPatch<TInnerElement>>? patches)
        where TElement : IEnumerable<TInnerElement>
        => arrayPatch.TryGetArrayPatchesInner(out patches);

    #endregion

    #endregion
}
