using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using System.Diagnostics;
using System.Reflection;

namespace Shyryi.Essentials.OutcomeResult.Mappers;

public static class RunResultMapper
{
    public static IRunResult<TValue> AsRunResult<TValue>(this IRunResult<TValue> result) => result;

    public static IRunOutcome AsRunOutcome<TValue>(this IRunResult<TValue> result) => result;

    public static IRunResult<OutputTValue> MapRunResult<InputTValue, OutputTValue>(this IRunResult<InputTValue> result, OutputTValue outputValue)
    {
        var sourceType = result.GetType();

        var openGenericType = sourceType.GetGenericTypeDefinition();

        var args = openGenericType.GetGenericArguments();

        Type constructedType;

        if (args.Length is 0)
        {
            constructedType = typeof(RunResult<OutputTValue>);
        }
        else if (args.Length is 1)
        {
            constructedType = openGenericType.MakeGenericType(typeof(OutputTValue));
        }
        else
        {
            var implementedInterface = sourceType.GetInterfaces()
                                                 .FirstOrDefault(i => i.IsGenericType
                                                                   && i.GetGenericTypeDefinition() == typeof(IRunResult<>));

            if (implementedInterface is null)
            {
                throw new UnreachableException();
            }

            var implementedInterfaceArg = implementedInterface.GetGenericArguments()
                                                              .FirstOrDefault();

            if (implementedInterfaceArg is null)
            {
                throw new UnreachableException();
            }

            var implementedInterfaceArgName = implementedInterfaceArg?.BaseType?.Name;

            if (implementedInterfaceArgName is null)
            {
                throw new UnreachableException();
            }

            List<Type> argList = new List<Type>(args.Length);

            var sourceArgs = sourceType.GetGenericArguments();

            for (int index = 0; index < args.Length; index++)
            {
                if (args[index].Name == implementedInterfaceArgName)
                {
                    argList.Add(typeof(OutputTValue));
                }
                else
                {
                    argList.Add(sourceArgs[index]);
                }
            }

            constructedType = openGenericType.MakeGenericType(argList.ToArray());
        }

        var newInstance = Activator.CreateInstance(constructedType);

        foreach (var field in sourceType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            var value = field.GetValue(result);

            var constructedField = constructedType.GetField(field.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (constructedField is null)
            {
                continue;
            }

            if (field.FieldType != constructedField.FieldType)
            {
                continue;
            }

            constructedField.SetValue(newInstance, value);
        }

        foreach (var property in sourceType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (!property.CanRead)
            {
                continue;
            }

            var value = property.GetValue(result);
            var constructedProperty = constructedType.GetProperty(property.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (constructedProperty is null)
            {
                continue;
            }

            if (!constructedProperty.CanWrite)
            {
                continue;
            }

            if (property.PropertyType != constructedProperty.PropertyType)
            {
                continue;
            }

            constructedProperty.SetValue(newInstance, value);
        }

        var output = newInstance as IRunResult<OutputTValue>;

        if (output is null)
        {
            throw new InvalidOperationException("Could not change value of result");
        }

        return output;
    }
}
