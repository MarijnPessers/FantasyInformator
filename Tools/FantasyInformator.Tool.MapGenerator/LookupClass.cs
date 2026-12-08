using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FantasyInformator.Tool.MapGenerator;

/// <summary>
/// A lookup class, read from its source file: its using directives, its full name, and one Map method per property
/// that holds a mapper one way.
/// </summary>
public sealed record LookupClass(
    IReadOnlyList<string> UsingDirectives,
    string FullName,
    IReadOnlyList<LookupMapMethod> MapMethods)
{
    public const string OneWayMapperName = "OneWayMapper";

    private static readonly CSharpParseOptions ParseOptions =
        CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview);

    /// <summary>
    /// Reads the lookup class in <paramref name="source"/>, and throws a <see cref="MapGeneratorException"/> when the
    /// source doesn't hold exactly one class directly inside a namespace, a property isn't a
    /// <c>OneWayMapper&lt;TInput, TModel&gt;</c>, an input can't be named, or two Map methods would clash.
    /// </summary>
    public static LookupClass Read(string source)
    {
        var root = CSharpSyntaxTree.ParseText(source, ParseOptions).GetCompilationUnitRoot();

        var classDeclaration = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToList() switch
        {
            [var onlyClass] => onlyClass,
            _ => throw new MapGeneratorException("A lookup class file must hold exactly one class."),
        };

        var namespaceDeclaration = classDeclaration.Parent as BaseNamespaceDeclarationSyntax
            ?? throw new MapGeneratorException(
                $"{classDeclaration.Identifier.Text} is not directly inside a namespace.");

        List<LookupMapMethod> mapMethods =
        [
            .. classDeclaration.Members.OfType<PropertyDeclarationSyntax>().Select(CreateMapMethod),
        ];

        ThrowWhenMapMethodsClash(mapMethods);

        return new(
            [.. root.Usings.Concat(namespaceDeclaration.Usings).Select(x => x.ToString())],
            $"{namespaceDeclaration.Name}.{classDeclaration.Identifier.Text}",
            mapMethods);
    }

    private static LookupMapMethod CreateMapMethod(PropertyDeclarationSyntax property) =>
        FindGenericNameOrNull(property.Type) is
        {
            Identifier.Text: OneWayMapperName,
            TypeArgumentList.Arguments: [var input, var model],
        }
            ? new(
                input.NormalizeWhitespace().ToString(),
                model.NormalizeWhitespace().ToString(),
                CreateInputName(input),
                property.Identifier.Text)
            : throw new MapGeneratorException(
                $"{property.Identifier.Text} is not a {OneWayMapperName}<TInput, TModel>.");

    private static GenericNameSyntax? FindGenericNameOrNull(TypeSyntax type) => type switch
    {
        GenericNameSyntax genericName => genericName,
        QualifiedNameSyntax { Right: GenericNameSyntax genericName } => genericName,
        AliasQualifiedNameSyntax { Name: GenericNameSyntax genericName } => genericName,
        _ => null,
    };

    private static string CreateInputName(TypeSyntax input) => input switch
    {
        TupleTypeSyntax tuple => string.Concat(tuple.Elements.Select(x =>
            x.Identifier.Text is { Length: > 0 } elementName ? elementName : CreateInputName(x.Type))),
        NullableTypeSyntax nullable => CreateInputName(nullable.ElementType),
        QualifiedNameSyntax qualifiedName => CreateInputName(qualifiedName.Right),
        AliasQualifiedNameSyntax aliasQualifiedName => CreateInputName(aliasQualifiedName.Name),
        SimpleNameSyntax simpleName => simpleName.Identifier.Text,
        _ => throw new MapGeneratorException($"The input {input} can't be named; put it in a tuple with a name."),
    };

    private static void ThrowWhenMapMethodsClash(List<LookupMapMethod> mapMethods)
    {
        var repeatedInputNames = mapMethods
            .GroupBy(x => x.InputName)
            .Where(x => x.Select(y => y.Input).Distinct().Count() > 1)
            .Select(x => $"{x.Key}: {string.Join(", ", x.Select(y => y.Input).Distinct())}")
            .ToList();

        if (repeatedInputNames.Count > 0)
        {
            throw new MapGeneratorException(
                "Inputs with the same name would get the same MapExtensions class: "
                + $"{string.Join("; ", repeatedInputNames)}.");
        }

        var repeatedPairs = mapMethods
            .GroupBy(x => (x.Input, x.Model))
            .Where(x => x.Count() > 1)
            .Select(x => $"{x.Key.Input} to {x.Key.Model}: {string.Join(", ", x.Select(y => y.MapperProperty))}")
            .ToList();

        if (repeatedPairs.Count > 0)
        {
            throw new MapGeneratorException(
                $"More than one property maps the same input into the same model: {string.Join("; ", repeatedPairs)}.");
        }
    }
}

/// <summary>
/// A Map method of a lookup class: the input and the model as written there, the name its MapExtensions class starts
/// with, and the property that holds its mapper.
/// </summary>
public sealed record LookupMapMethod(string Input, string Model, string InputName, string MapperProperty);
