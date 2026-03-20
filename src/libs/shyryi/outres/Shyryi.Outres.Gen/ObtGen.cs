using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shyryi.Outres.Gen.Entities;
using Shyryi.Outres.Gen.Extensions;
using Shyryi.Outres.Gen.Sources.Attributes;
using Shyryi.Outres.Gen.Sources.Classes;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Shyryi.Outres.Gen;

// OutresByTemplateClassGenerator
[Generator]
public class ObtGen :
    IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider
                              .CreateSyntaxProvider(predicate: static (node, _) => IsSyntaxTargetForGeneration(node),
                                                    transform: static (ctx, _) => GetSemanticTargetForGeneration(ctx))
                              .Where(m => m is not null);

        var compilation = context.CompilationProvider
                                 .Combine(provider.Collect());

        context.RegisterSourceOutput(compilation, Execute);
    }

    static bool IsSyntaxTargetForGeneration(SyntaxNode node)
    {
        if (node is not ClassDeclarationSyntax classSyntax || classSyntax.AttributeLists.Count == 0)
            return false;

        foreach (var attrList in classSyntax.AttributeLists)
        {
            if (attrList.Attributes.Count > 0)
                return true;
        }

        return false;
    }

    static ClassDeclarationSyntax GetSemanticTargetForGeneration(GeneratorSyntaxContext context)
    {
        var classDeclarationSyntax = (ClassDeclarationSyntax)context.Node;

        var attributeSymbols = classDeclarationSyntax.AttributeLists
                                                      .SelectMany(list => list.Attributes)
                                                      .Select(syntax => context.SemanticModel.GetSymbolInfo(syntax).Symbol as IMethodSymbol)
                                                      .Where(symbol => symbol is not null)
                                                      .ToList();

        var generateOutresByTemplateAttribute = AttributeSources.GenerateOutresByTemplateAttribute
                                                                .FirstOrDefaultIn(attributeSymbols);

        var outresTemplateAttribute = AttributeSources.OutresTemplateAttribute
                                                      .FirstOrDefaultIn(attributeSymbols);
        if (generateOutresByTemplateAttribute is null && outresTemplateAttribute is null)
        {
            return null;
        }

        var classSymbol = context.SemanticModel.GetDeclaredSymbol(classDeclarationSyntax) as INamedTypeSymbol;
        if (classSymbol is null)
        {
            return null;
        }

        return classDeclarationSyntax;
    }

    private void Execute(SourceProductionContext context, (Compilation Left, ImmutableArray<ClassDeclarationSyntax> Right) tuple)
    {
        var (compilation, classDecls) = tuple;

        var classDeclByTemplatePairs = GetClassDeclarationSyntaxByTemplatePairs(compilation, classDecls);

        var generatedClassDeclByTemplatePairs = GetClassDeclarationSyntaxByTemplateToGeneratePairs(compilation, classDecls);

        var attributeSymbol = compilation.GetTypeByMetadataName(AttributeSources.GenerateOutresByTemplateAttribute.AttributeFullName);

        foreach (var classDeclByTemplatePair in classDeclByTemplatePairs)
        {
            var templateClassDecl = classDeclByTemplatePair.Value;

            BaseTypeSyntax templateBaseClassSyntax = null;

            if (templateClassDecl.BaseList != null)
            {
                var model = compilation.GetSemanticModel(templateClassDecl.SyntaxTree);

                foreach (var baseType in templateClassDecl.BaseList.Types)
                {
                    var typeInfo = model.GetTypeInfo(baseType.Type);

                    if (typeInfo.Type is INamedTypeSymbol typeSymbol && typeSymbol.TypeKind == TypeKind.Class)
                    {
                        templateBaseClassSyntax = baseType;
                        break; // Клас може мати лише один базовий клас, тому можна одразу вийти
                    }
                }
            }

            ClassDeclarationSyntax templateBaseClassDecl = null;

            if (templateBaseClassSyntax != null)
            {
                var model = compilation.GetSemanticModel(templateClassDecl.SyntaxTree);

                var typeInfo = model.GetTypeInfo(templateBaseClassSyntax.Type);

                if (typeInfo.Type is INamedTypeSymbol baseTypeSymbol)
                {
                    // Тепер треба знайти серед усіх класів ту декларацію, яка відповідає символу baseTypeSymbol
                    foreach (var classDecl in classDecls)
                    {
                        var classModel = compilation.GetSemanticModel(classDecl.SyntaxTree);
                        var classSymbol = classModel.GetDeclaredSymbol(classDecl);

                        if (classSymbol is INamedTypeSymbol declaredSymbol && (SymbolEqualityComparer.Default.Equals(declaredSymbol, baseTypeSymbol) || declaredSymbol.OriginalDefinition != null && baseTypeSymbol.OriginalDefinition != null && SymbolEqualityComparer.Default.Equals(declaredSymbol.OriginalDefinition, baseTypeSymbol.OriginalDefinition)))
                        {
                            templateBaseClassDecl = classDecl;
                            break;
                        }
                    }
                }
            }


            var templateClassName = classDeclByTemplatePair.Value.Identifier.Text;

            var validGeneratedClassDeclByTemplatePairs = generatedClassDeclByTemplatePairs.Where(pair => SymbolEqualityComparer.Default.Equals(pair.Key, classDeclByTemplatePair.Key));

            var groupedValidGeneratedClassDeclByTemplatePairs = validGeneratedClassDeclByTemplatePairs.GroupBy(pair => pair.Value)
                                                                                                      .ToDictionary(group => group.Key, group => group.ToArray());

            var oldTypeName = templateClassDecl.Identifier.Text;

            // Pre-compute once — обидві гілки базового класу використовують однакові typeArgs
            TypeSyntax[] typeArgs = null;
            if (templateBaseClassDecl?.TypeParameterList != null)
            {
                typeArgs = templateBaseClassDecl.TypeParameterList.Parameters
                    .Select(p => SyntaxFactory.ParseTypeName(p.Identifier.Text))
                    .ToArray();
            }

            foreach (var groupedValidGeneratedClassDeclByTemplatePair in groupedValidGeneratedClassDeclByTemplatePairs)
            {
                // Усі пари в групі мають однаковий .Value (= ключ групи) — обчислюємо один раз
                var generatedClassDecl = groupedValidGeneratedClassDeclByTemplatePair.Key;
                var generatedClassModel = compilation.GetSemanticModel(generatedClassDecl.SyntaxTree);
                var generatedClassSymbol = generatedClassModel.GetDeclaredSymbol(generatedClassDecl) as INamedTypeSymbol;

                if (generatedClassSymbol is null) continue;

                var generateAttrsList = generatedClassSymbol.GetAttributes()
                    .Where(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attributeSymbol))
                    .ToList();

                var groupValidGeneratedClassDeclByTemplatePairs = groupedValidGeneratedClassDeclByTemplatePair.Value;

                foreach (var groupValidGeneratedClassDeclByTemplatePair in groupValidGeneratedClassDeclByTemplatePairs)
                {
                    var generateAttr = (AttributeData)null;

                    foreach (var attr in generateAttrsList)
                    {
                        var templateArg = attr.NamedArguments.FirstOrDefault(arg => arg.Key == AttributeSources.OutresTemplateAttribute.TemplatePropName).Value;

                        var templateValue = templateArg.Value as INamedTypeSymbol;

                        if (SymbolEqualityComparer.Default.Equals(templateValue, groupValidGeneratedClassDeclByTemplatePair.Key))
                        {
                            generateAttr = attr;
                            break;
                        }
                    }

                    var generatedClassNameArg = generateAttr.NamedArguments.FirstOrDefault(arg => arg.Key == AttributeSources.GenerateOutresByTemplateAttribute.GeneratedClassNamePropName).Value;
                    var generatedClassParentNameArg = generateAttr.NamedArguments.FirstOrDefault(arg => arg.Key == AttributeSources.GenerateOutresByTemplateAttribute.GeneratedClassParentNamePropName).Value;

                    var generatedClassName = generatedClassNameArg.Value as string;
                    var generatedClassParentName = generatedClassParentNameArg.Value as string;

                    // Формуємо TypeSyntax для нового базового класу (з урахуванням generic)
                    TypeSyntax baseClassTypeSyntax;
                    if (!string.IsNullOrWhiteSpace(generatedClassParentName))
                    {
                        baseClassTypeSyntax = typeArgs != null
                            ? (TypeSyntax)SyntaxFactory.GenericName(
                                SyntaxFactory.Identifier(generatedClassParentName),
                                SyntaxFactory.TypeArgumentList(SyntaxFactory.SeparatedList(typeArgs)))
                            : SyntaxFactory.IdentifierName(generatedClassParentName);
                    }
                    else
                    {
                        baseClassTypeSyntax = typeArgs != null
                            ? (TypeSyntax)SyntaxFactory.GenericName(
                                generatedClassDecl.Identifier,
                                SyntaxFactory.TypeArgumentList(SyntaxFactory.SeparatedList(typeArgs)))
                            : SyntaxFactory.IdentifierName(generatedClassDecl.Identifier);
                    }

                    var baseTypes = templateClassDecl.BaseList?.Types
                                    .ToList() ?? new List<BaseTypeSyntax>();

                    if (templateBaseClassDecl is null)
                    {
                        // Не було базового класу - додаємо новий
                        baseTypes.Insert(0, SyntaxFactory.SimpleBaseType(baseClassTypeSyntax));
                    }
                    else
                    {
                        // Заміна існуючого базового класу
                        for (int i = 0; i < baseTypes.Count; i++)
                        {
                            var typeSyntax = baseTypes[i].Type;

                            // Перевіряємо по ідентифікатору (або повного типу, якщо потрібна підтримка generic)
                            if (typeSyntax is IdentifierNameSyntax id && id.Identifier.Text == templateBaseClassDecl.Identifier.Text ||
                                typeSyntax is GenericNameSyntax gen && gen.Identifier.Text == templateBaseClassDecl.Identifier.Text)
                            {
                                baseTypes[i] = SyntaxFactory.SimpleBaseType(baseClassTypeSyntax);
                            }
                        }
                    }

                    var newBaseList = SyntaxFactory.BaseList(SyntaxFactory.SeparatedList(baseTypes));
                    var modifiers = templateClassDecl.Modifiers;
                    var typeParams = templateClassDecl.TypeParameterList;
                    var constraints = templateClassDecl.ConstraintClauses;

                    // Замінюємо internal на public (один прохід)
                    var updatedModifiers = new List<SyntaxToken>(modifiers.Count);
                    var hasPublic = false;
                    foreach (var m in modifiers)
                    {
                        if (m.Kind() == SyntaxKind.InternalKeyword) continue;
                        if (m.Kind() == SyntaxKind.PublicKeyword) hasPublic = true;
                        updatedModifiers.Add(m);
                    }
                    if (!hasPublic)
                        updatedModifiers.Insert(0, SyntaxFactory.Token(SyntaxKind.PublicKeyword));

                    var newGeneratedClassDecl = SyntaxFactory.ClassDeclaration(generatedClassName)
                        .WithModifiers(SyntaxFactory.TokenList(updatedModifiers))                       // модифікатори з шаблону + partial
                        .WithBaseList(newBaseList)                      // базовий клас
                        .WithTypeParameterList(typeParams)              // generic-параметри
                        .WithConstraintClauses(constraints);

                    // Видаляємо атрибути [OutresTemplate(...)], якщо вони є
                    var filteredAttrLists = templateClassDecl.AttributeLists
                                                             .Where(attrList =>
                                                                 !attrList.Attributes.Any(attr =>
                                                                 {
                                                                     var name = attr.Name.ToString();
                                                                     return name == "OutresTemplate" || name.EndsWith(".OutresTemplate");
                                                                 }))
                                                             .ToList();

                    newGeneratedClassDecl = newGeneratedClassDecl.WithAttributeLists(SyntaxFactory.List(filteredAttrLists));

                    var templateRoot = templateClassDecl.SyntaxTree.GetCompilationUnitRoot();
                    var generatedRoot = generatedClassDecl.SyntaxTree.GetCompilationUnitRoot();

                    // Створюємо namespace
                    var templateNamespaceDecl = templateRoot.Members
                                                            .OfType<NamespaceDeclarationSyntax>()
                                                            .FirstOrDefault();

                    var templateScopedNamespaceDecl = templateRoot.Members
                                                                  .OfType<FileScopedNamespaceDeclarationSyntax>()
                                                                  .FirstOrDefault();

                    var generatedNamespaceDecl = generatedRoot.Members
                                                              .OfType<NamespaceDeclarationSyntax>()
                                                              .FirstOrDefault();

                    var generatedScopedNamespaceDecl = generatedRoot.Members
                                                                    .OfType<FileScopedNamespaceDeclarationSyntax>()
                                                                    .FirstOrDefault();

                    var rewriter = new ReplaceTypeRewriter(templateClassDecl.Identifier.Text, generatedClassName);
                    newGeneratedClassDecl = newGeneratedClassDecl.WithMembers(
                        SyntaxFactory.List(templateClassDecl.Members.Select(m => (MemberDeclarationSyntax)rewriter.Visit(m))));

                    MemberDeclarationSyntax memberToAddToTemplate;

                    if (generatedNamespaceDecl != null)
                    {
                        // Вкладаємо клас у namespace
                        var newNamespaceDecl = generatedNamespaceDecl.WithMembers(SyntaxFactory.SingletonList<MemberDeclarationSyntax>(newGeneratedClassDecl));
                        memberToAddToTemplate = newNamespaceDecl;
                    }
                    if (generatedScopedNamespaceDecl != null)
                    {
                        // Вкладаємо клас у namespace
                        var newNamespaceDecl = generatedScopedNamespaceDecl.WithMembers(SyntaxFactory.SingletonList<MemberDeclarationSyntax>(newGeneratedClassDecl));
                        memberToAddToTemplate = newNamespaceDecl;
                    }
                    else
                    {
                        // Якщо namespace немає — просто клас
                        memberToAddToTemplate = newGeneratedClassDecl;
                    }

                    var generatedClassNamespaceName = templateNamespaceDecl?.Name?.ToString() ?? templateScopedNamespaceDecl?.Name?.ToString();

                    // Створюємо список using’ів
                    var usings = templateRoot.Usings
                        .Concat(generatedRoot.Usings)
                        .Concat([SyntaxFactory.UsingDirective(SyntaxFactory.ParseName(generatedClassNamespaceName))]);

                    var distinctUsings = usings
                        .GroupBy(u => u.Name.ToString())
                        .Select(g => g.First());

                    var templateUsings = SyntaxFactory.List(distinctUsings);

                    // Створюємо CompilationUnit
                    var templateCompilationUnit = SyntaxFactory.CompilationUnit()
                                                               .WithUsings(SyntaxFactory.List(templateUsings))
                                                               .WithMembers(SyntaxFactory.SingletonList(memberToAddToTemplate));

                    // Генеруємо фінальний код
                    var generatedTemplateSource = templateCompilationUnit.NormalizeWhitespace().ToFullString();

                    var generatedTemplateFileName = $"{generatedClassName}.{templateClassName}.g.cs";
                    context.AddSource(generatedTemplateFileName, generatedTemplateSource);

                    GenerateAdditionalSource(context, compilation, newGeneratedClassDecl, generatedTemplateFileName, generatedTemplateSource);
                }
            }
        }
    }

    private Dictionary<INamedTypeSymbol, ClassDeclarationSyntax> GetClassDeclarationSyntaxByTemplatePairs(Compilation compilation, ImmutableArray<ClassDeclarationSyntax> classDecls)
    {
        var result = new Dictionary<INamedTypeSymbol, List<ClassDeclarationSyntax>>(SymbolEqualityComparer.Default);

        var attributeSymbol = compilation.GetTypeByMetadataName(AttributeSources.OutresTemplateAttribute.AttributeFullName);

        if (attributeSymbol is null) return new Dictionary<INamedTypeSymbol, ClassDeclarationSyntax>(SymbolEqualityComparer.Default);

        foreach (var classDecl in classDecls)
        {
            var model = compilation.GetSemanticModel(classDecl.SyntaxTree);
            var symbol = model.GetDeclaredSymbol(classDecl);

            if (symbol is null) continue;

            var sourceText = classDecl.SyntaxTree.ToString();

            foreach (var attr in symbol.GetAttributes())
            {
                if (!SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attributeSymbol)) continue;

                var templateArg = attr.NamedArguments.FirstOrDefault(arg => arg.Key == AttributeSources.OutresTemplateAttribute.TemplatePropName).Value;

                var templateValue = templateArg.Value as INamedTypeSymbol;

                if (templateValue is null) continue;

                if (!sourceText.Contains(templateValue.Name)) continue;

                if (!result.TryGetValue(templateValue, out var list))
                {
                    list = new List<ClassDeclarationSyntax>();
                    result[templateValue] = list;
                }

                list.Add(classDecl);
            }
        }

        return result.ToDictionary(pair => pair.Key, pair => pair.Value.FirstOrDefault(), (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default);
    }

    private List<KeyValuePair<INamedTypeSymbol, ClassDeclarationSyntax>> GetClassDeclarationSyntaxByTemplateToGeneratePairs(Compilation compilation, ImmutableArray<ClassDeclarationSyntax> classDecls)
    {
        var result = new List<KeyValuePair<INamedTypeSymbol, ClassDeclarationSyntax>>();

        var attributeSymbol = compilation.GetTypeByMetadataName(AttributeSources.GenerateOutresByTemplateAttribute.AttributeFullName);

        if (attributeSymbol is null) return result;

        foreach (var classDecl in classDecls)
        {
            var model = compilation.GetSemanticModel(classDecl.SyntaxTree);
            var symbol = model.GetDeclaredSymbol(classDecl);

            if (symbol is null) continue;

            foreach (var attr in symbol.GetAttributes())
            {
                if (!SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attributeSymbol)) continue;

                var templateArg = attr.NamedArguments.FirstOrDefault(arg => arg.Key == AttributeSources.GenerateOutresByTemplateAttribute.TemplateTypePropName).Value;

                var templateValue = templateArg.Value as INamedTypeSymbol;

                if (templateValue is null) continue;

                var pair = new KeyValuePair<INamedTypeSymbol, ClassDeclarationSyntax>(templateValue, classDecl);

                result.Add(pair);
            }
        }

        return result;
    }

    private void GenerateAdditionalSource(SourceProductionContext context, Compilation compilation, ClassDeclarationSyntax classDecl, string originalFileName, string originalSource)
    {
        var options = (CSharpParseOptions)compilation.SyntaxTrees
                                                     .FirstOrDefault()?
                                                     .Options
                   ?? new CSharpParseOptions();

        var syntaxTree = CSharpSyntaxTree.ParseText(originalSource, options, path: originalFileName);
        var newCompilation = compilation.AddSyntaxTrees(syntaxTree);

        var symbol = newCompilation.GetNamedTypeSymbolByFileName(originalFileName);

        if (symbol is null) return;

        var newRoot = syntaxTree.GetRoot();
        var newClassDecl = newRoot.DescendantNodes().OfType<ClassDeclarationSyntax>()
                                 .FirstOrDefault(c => c.Identifier.Text == classDecl.Identifier.Text);
        if (newClassDecl == null) return;

        var newClassModel = newCompilation.GetSemanticModel(syntaxTree);
        var newClassSymbol = newClassModel.GetDeclaredSymbol(newClassDecl);

        if (newClassSymbol is null) return;

        var attributeSymbol = newCompilation.GetTypeByMetadataName(AttributeSources.GenerateCtorNewUtilAttribute.AttributeFullName);

        var attrs = newClassSymbol.GetAttributes().FirstOrDefault(attr => SymbolEqualityComparer.Default.Equals(attr.AttributeClass, attributeSymbol));

        if (attrs != null)
        {
            var source = ClassSources.CtorNewUtilClass
                                     .GetSource(newClassSymbol);

            var fileName = originalFileName.Replace(".g.cs", ".c.g.cs");

            context.AddSource(fileName, source);
        }
    }
}
