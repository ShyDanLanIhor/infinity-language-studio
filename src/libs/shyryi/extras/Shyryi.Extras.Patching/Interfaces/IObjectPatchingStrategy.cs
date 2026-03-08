using Shyryi.Extras.Patching.Impl;
using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Extras.Patching.Interfaces;

public interface IObjectPatchingStrategy
{
    string? GetJsonParameterName(ObjectPatch.Context objPatchContext, string propName);

    bool TryGetPropertyAsValue<TPropertyValue>(ObjectPatch.Context objPatchContext, string propName, [NotNullWhen(true)] out TPropertyValue? value);

    bool TryGetPropertyAsObjectPatch<TPropertyValue>(ObjectPatch.Context objPatchContext, string propName, [NotNullWhen(true)] out ObjectPatch<TPropertyValue>? value);

    bool TryGetPropertyAsValues<TPropertyElementValue>(ObjectPatch.Context objPatchContext, string propName, [NotNullWhen(true)] out IEnumerable<TPropertyElementValue>? values);

    bool TryGetPropertyAsArrayPatch<TPropertyElementValue>(ObjectPatch.Context objPatchContext, string propName, [NotNullWhen(true)] out ArrayPatch<TPropertyElementValue>? value);

    object? AsObject(ObjectPatch.Context objPatchContext);

    ObjectPatch<TBase>? AsObjectPatchOfBase<TBase>(ObjectPatch.Context objPatchContext);
}
