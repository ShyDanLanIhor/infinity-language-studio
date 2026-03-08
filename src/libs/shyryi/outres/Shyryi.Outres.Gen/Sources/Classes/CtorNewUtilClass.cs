using Microsoft.CodeAnalysis;
using Shyryi.Outres.Gen.Extensions;
using Shyryi.Outres.Gen.Sources.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Shyryi.Outres.Gen.Sources.Classes;

public static partial class ClassSources
{
    public static class CtorNewUtilClass
    {
        public const string SourceTemplate =
                """
                using Shyryi.Essentials.OutcomeResult;
                
                namespace <:-Class Namespace-:>
                {
                    public partial class <:-Class Name-:>
                    {
                <:-Ctor Methods-:>
                    }
                }
                """;

        public static string GetSource(INamedTypeSymbol symbol)
        {
            var classNamespace = symbol.ContainingNamespace.ToDisplayString();
            var className = symbol.Name;

            var constructors = symbol.Constructors;

            var ctorSource = string.Empty;
            foreach (var constructor in constructors)
            {
                var data = AttributeSources.IgnoreCtorNewUtilAttribute
                                           .FirstOrDefaultIn(constructor);

                if (data is not null)
                {
                    continue;
                }

                var source = GetSourceWithCtors(constructor);

                ctorSource += source;
                ctorSource += "\r\n";
            }

            return SourceTemplate.ReplaceTokens(new()
            {
                { "Class Namespace", classNamespace },
                { "Class Name", className },
                { "Ctor Methods", ctorSource },
            });
        }

        public const string CtorTemplate =
                """
                        public static <:-Class Name-:><:-Generic Types-:> <:-Method Name-:><:-Generic Types-:>(<:-Ctor Parameters Definition-:>)<:-Generic Types Where-:>
                        {
                            return new <:-Class Name-:><:-Generic Types-:>(<:-Ctor Parameters-:>);
                        }
                """;

        private static string GetSourceWithCtors(IMethodSymbol symbol)
        {
            var className = symbol.ContainingType.Name;

            var genericTypesSource = string.Empty;
            var genericTypeConstraintsSource = string.Empty;

            var isGenericType = symbol.ContainingType.IsGenericType;

            if (isGenericType)
            {
                var typeParams = symbol.ContainingType.TypeParameters;

                genericTypesSource = $"<{string.Join(", ", typeParams.Select(tp => tp.Name))}>";

                foreach (var param in typeParams)
                {
                    List<string> constraints = [];

                    if (param.HasValueTypeConstraint)
                    {
                        constraints.Add("struct");
                    }

                    if (param.HasReferenceTypeConstraint)
                    {
                        constraints.Add("class");
                    }

                    if (param.HasNotNullConstraint)
                    {
                        constraints.Add("notnull");
                    }

                    if (param.HasUnmanagedTypeConstraint)
                    {
                        constraints.Add("unmanaged");
                    }

                    constraints.AddRange(param.ConstraintTypes.Select(ct => ct.ToDisplayString()));

                    if (param.HasConstructorConstraint)
                    {
                        constraints.Add("new()");
                    }

                    if (constraints.Any())
                    {
                        var whereStatement = $"            where {param.Name} : ";

                        genericTypeConstraintsSource += $"\r\n{whereStatement}{string.Join($",\r\n{new string(' ', whereStatement.Length)}", constraints)}";
                    }
                }
            }

            var ctorParamsWithTypesSource = string.Empty;
            var ctorParamsSource = string.Empty;

            var hasCtorParams = symbol.Parameters.Any();

            if (hasCtorParams)
            {
                ctorParamsWithTypesSource = string.Join(", ", symbol.Parameters.Select(p => $"{p.Type.ToDisplayString()} {p.Name}"));

                ctorParamsSource = string.Join(", ", symbol.Parameters.Select(p => p.Name));
            }

            var nameAttribute = AttributeSources.NamedCtorNewUtilAttribute
                                                .FirstOrDefaultIn(symbol);

            var methodNameArg = nameAttribute?.NamedArguments
                                              .FirstOrDefault(kv => kv.Key == "MethodName")
                                              .Value;

            var methodName = methodNameArg?.Value as string ?? "New";

            return CtorTemplate.ReplaceTokens(new()
            {
                { "Class Name", className },
                { "Generic Types", genericTypesSource },
                { "Generic Types Where", genericTypeConstraintsSource },
                { "Ctor Parameters Definition", ctorParamsWithTypesSource },
                { "Ctor Parameters", ctorParamsSource },
                { "Method Name", methodName }
            });
        }

        public const string FileExtension = ".g.cs";

        public static string GetFileName(INamedTypeSymbol symbol)
        {
            var className = symbol.Name;

            return $"{className}{FileExtension}";
        }
    }
}
