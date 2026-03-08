using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;

namespace Shyryi.Outres.Gen.Sources.Interfaces;

public static partial class InterfaceSources
{
    public static class IOutresBase
    {
        public static string InterfaceName = typeof(IOutresBase).Name;

        public static string InterfaceNamespace = InterfaceCommonNamespace;

        public static string InterfaceFullName = $"{InterfaceNamespace}.{InterfaceName}";

        public static INamedTypeSymbol FirstOrDefaultIn(IEnumerable<INamedTypeSymbol> symbols)
        {
            return symbols.FirstOrDefault(symbol =>
            {
                var symbolFullName = symbol.ToDisplayString();

                return symbolFullName == InterfaceFullName;
            });
        }
    }
}
