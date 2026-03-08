using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;

namespace Shyryi.Outres.Gen.Sources.Attributes;

public static partial class AttributeSources
{
    public static class GenerateOutresByTemplateAttribute
    {
        public static string AttributeName = typeof(GenerateOutresByTemplateAttribute).Name;

        public static string AttributeNamespace = AttributeCommonNamespace;

        public static string AttributeFullName = $"{AttributeNamespace}.{AttributeName}";

        public static string TemplateTypePropName = "TemplateType";

        public static string GeneratedClassNamePropName = "GeneratedClassName";

        public static string GeneratedClassParentNamePropName = "GeneratedClassParentName";

        public static IMethodSymbol FirstOrDefaultIn(IEnumerable<IMethodSymbol> symbols)
        {
            return symbols.FirstOrDefault(symbol =>
            {
                var symbolFullName = symbol.ContainingType.ToDisplayString();

                return symbolFullName == AttributeFullName;
            });
        }
    }
}
