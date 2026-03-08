using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;

namespace Shyryi.Outres.Gen.Sources.Attributes;

public static partial class AttributeSources
{
    public static class GenerateCtorNewUtilAttribute
    {
        public static string AttributeName = typeof(GenerateCtorNewUtilAttribute).Name;

        public static string AttributeNamespace = AttributeCommonNamespace;

        public static string AttributeFullName = $"{AttributeNamespace}.{AttributeName}";

        public static IMethodSymbol FirstOrDefaultIn(IEnumerable<IMethodSymbol> symbols)
        {
            return symbols.FirstOrDefault(symbol =>
            {
                var symbolFullName = symbol.ContainingType
                                           .ToDisplayString();

                return symbolFullName == AttributeFullName;
            });
        }
    }
}