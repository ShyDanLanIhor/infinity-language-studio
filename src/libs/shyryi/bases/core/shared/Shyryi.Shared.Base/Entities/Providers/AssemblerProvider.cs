using Shyryi.Essentials.Attributes;
using Shyryi.Essentials.Utils.Reflection;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;
using System.Reflection;

namespace Shyryi.Shared.Base.Entities.Providers;

public static class AssemblerProvider
{
    private static readonly Type[] _assemblerTypes;

    static AssemblerProvider()
    {
        var allLoadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        var attributeAssembly = typeof(AssemblerAttribute).Assembly;

        var referencingAssemblies = allLoadedAssemblies.Where(assembly => !assembly.IsDefault())
                                                       .Where(assembly => assembly.GetReferencedAssemblies().Any(rs => rs.FullName == attributeAssembly.FullName))
                                                       .ToArray();

        var types = referencingAssemblies.SelectMany(a => a.GetTypes());

        var assemblerTypes = types.Where(type => type.GetCustomAttribute<AssemblerAttribute>() is not null
                                              && type.IsStatic())
                                  .ToArray();

        _assemblerTypes = assemblerTypes;
    }

    public static AssemblerTypeInfo? GetAssemblerByEntityType(Type entityType)
    {
        if (entityType is null) throw new ArgumentException(nameof(entityType));

        var assemblerType = _assemblerTypes.SingleOrDefault(type => type.GetCustomAttribute<AssemblerAttribute>()!.EntityType == entityType);

        var info = assemblerType is not null ? new AssemblerTypeInfo(assemblerType) : (AssemblerTypeInfo?)null;

        return info;
    }

    public static void InjectEntityGeneric<TDest, TSource>(TDest dest, TSource src)
        where TDest : notnull
        where TSource : notnull
    {
        InjectionUtil.InjectBySameName(dest, src);
    }

    public static void InjectDtoGeneric<TDest, TSource>(TDest dest, TSource src)
        where TDest : notnull
        where TSource : notnull
    {
        var destType = typeof(TDest);
        var srcType = typeof(TSource);

        var assemblerInfo = GetAssemblerByEntityType(srcType)
                         ?? throw new InvalidOperationException($"No assembler found for entity type {srcType.FullName}.");
        var injectionMethods = assemblerInfo.GetDtoInjectionMethodFor(destType, srcType);

        foreach (var injectionMethod in injectionMethods)
        {
            injectionMethod.Invoke(dest, src);
            return;
        }

        InjectionUtil.InjectBySameName(dest, src);
    }

    public static TDest CreateEntityGeneric<TDest, TSource>(TSource src)
        where TDest : notnull
        where TSource : notnull
    {
        var destType = typeof(TDest);
        var srcType = typeof(TSource);

        var assemblerInfo = GetAssemblerByEntityType(destType)
                         ?? throw new InvalidOperationException($"No assembler found for entity type {destType.FullName}.");
        var creationMethods = assemblerInfo.GetEntityCreationMethodFor(destType, srcType);

        foreach (var creationMethod in creationMethods)
        {
            return (TDest)creationMethod.Invoke(src)!;
        }

        var defaultCtor = destType.GetConstructor(Type.EmptyTypes);
        if (defaultCtor is null)
            throw new InvalidOperationException($"No suitable creation method found for destination type {destType.FullName} and source type {srcType.FullName}, and destination type does not have a parameterless constructor.");

        return (TDest)defaultCtor.Invoke(null);
    }

    public static TDest CreateDtoGeneric<TDest, TSource>()
        where TDest : notnull
    {
        var destType = typeof(TDest);
        var srcType = typeof(TSource);

        var assemblerInfo = GetAssemblerByEntityType(srcType)
                         ?? throw new InvalidOperationException($"No assembler found for entity type {srcType.FullName}.");
        var creationMethods = assemblerInfo.GetDtoCreationMethodFor(destType);

        foreach (var creationMethod in creationMethods)
        {
            return (TDest)creationMethod.Invoke()!;
        }

        var defaultCtor = destType.GetConstructor(Type.EmptyTypes);
        if (defaultCtor is null)
            throw new InvalidOperationException($"No suitable creation method found for destination type {destType.FullName}, and destination type does not have a parameterless constructor.");

        return (TDest)defaultCtor.Invoke(null);
    }
}

public readonly struct AssemblerTypeInfo
{
    public Type AssemblerType { get; }

    public AssemblerTypeInfo(Type assemblerType)
    {
        AssemblerType = assemblerType;
    }

    public IEnumerable<AssemblerEntityCreationMethodInfo> GetEntityCreationMethodFor(Type returnType, Type parameterType)
    {
        var mappingMethods = AssemblerType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                                          .Where(method => method.GetCustomAttribute<CreationMethodAttribute>() is not null)
                                          .ToArray();

        foreach (var mappingMethod in mappingMethods)
        {
            var parameters = mappingMethod.GetParameters();
            if (parameters.Length is not 1) continue;

            var parameter = parameters[0];

            if (parameter.ParameterType != parameterType) continue;
            if (mappingMethod.ReturnType != returnType) continue;

            yield return new AssemblerEntityCreationMethodInfo(mappingMethod);
        }
    }

    public IEnumerable<AssemblerDtoCreationMethodInfo> GetDtoCreationMethodFor(Type returnType)
    {
        var mappingMethods = AssemblerType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                                          .Where(method => method.GetCustomAttribute<CreationMethodAttribute>() is not null)
                                          .ToArray();

        foreach (var mappingMethod in mappingMethods)
        {
            var parameters = mappingMethod.GetParameters();
            if (parameters.Length is not 0) continue;

            if (mappingMethod.ReturnType != returnType) continue;

            yield return new AssemblerDtoCreationMethodInfo(mappingMethod);
        }
    }

    public IEnumerable<AssemblerInjectionMethodInfo> GetDtoInjectionMethodFor(Type destType, Type srcType)
    {
        var mappingMethods = AssemblerType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                                          .Where(method => method.GetCustomAttribute<DtoInjectionMethodAttribute>() is not null)
                                          .ToArray();

        foreach (var mappingMethod in mappingMethods)
        {
            var parameters = mappingMethod.GetParameters();
            if (parameters.Length is not 2) continue;

            if (!parameters.Any(param => param.ParameterType.IsAssignableFrom(srcType))) continue;
            if (!parameters.Any(param => param.ParameterType.IsAssignableFrom(destType))) continue;

            yield return new AssemblerInjectionMethodInfo(mappingMethod);
        }
    }
}

public readonly struct AssemblerEntityCreationMethodInfo
{
    public MethodInfo MethodInfo { get; }

    public AssemblerEntityCreationMethodInfo(MethodInfo methodInfo)
    {
        MethodInfo = methodInfo;
    }

    public object? Invoke(object? paramValue)
    {
        return MethodInfo.Invoke(null, new[] { paramValue })
            ?? throw new InvalidOperationException("Method invocation returned null.");
    }
}

public readonly struct AssemblerDtoCreationMethodInfo
{
    public MethodInfo MethodInfo { get; }

    public AssemblerDtoCreationMethodInfo(MethodInfo methodInfo)
    {
        MethodInfo = methodInfo;
    }

    public object? Invoke()
    {
        return MethodInfo.Invoke(null, null)
            ?? throw new InvalidOperationException("Method invocation returned null.");
    }
}

public readonly struct AssemblerInjectionMethodInfo
{
    public MethodInfo MethodInfo { get; }

    public AssemblerInjectionMethodInfo(MethodInfo methodInfo)
    {
        MethodInfo = methodInfo;
    }

    public void Invoke(object? param1Value, object? param2Value)
    {
        var methodParams = MethodInfo.GetParameters();
        if (methodParams.Length != 2)
            throw new InvalidOperationException("Method must have exactly two parameters.");

        var methodParam1Type = methodParams[0].ParameterType;
        var methodParam2Type = methodParams[1].ParameterType;

        // EF returns subclasses of the entities, so a value is asked whether it fits, not whether its type is the same.
        var paramsArr = (object?[])null!;
        if (methodParam1Type.IsInstanceOfType(param1Value) && methodParam2Type.IsInstanceOfType(param2Value))
        {
            paramsArr = new[] { param1Value, param2Value };
        }
        else if (methodParam1Type.IsInstanceOfType(param2Value) && methodParam2Type.IsInstanceOfType(param1Value))
        {
            paramsArr = new[] { param2Value, param1Value };
        }
        else
        {
            throw new InvalidOperationException("Parameter types do not match method signature.");
        }

        MethodInfo.Invoke(null, paramsArr);
    }
}