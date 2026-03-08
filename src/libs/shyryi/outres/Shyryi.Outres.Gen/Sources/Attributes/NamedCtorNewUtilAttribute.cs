using Microsoft.CodeAnalysis;
using System.Linq;

namespace Shyryi.Outres.Gen.Sources.Attributes;

public static partial class AttributeSources
{
    public static class NamedCtorNewUtilAttribute
    {
        public static string AttributeName = typeof(NamedCtorNewUtilAttribute).Name;

        public static string AttributeNamespace = AttributeCommonNamespace;

        public static string AttributeFullName = $"{AttributeNamespace}.{AttributeName}";

        public static AttributeData FirstOrDefaultIn(IMethodSymbol symbol)
        {
            var attributes = symbol.GetAttributes();

            var attribute = attributes.FirstOrDefault(attr => attr.AttributeClass?
                                                                  .ToDisplayString() == AttributeFullName);

            return attribute;
        }
    }
}
