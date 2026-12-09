namespace FantasyInformator.Tool.MapGenerator;

/// <summary>
/// The command line arguments of the Map generator.
/// </summary>
public sealed record MapGeneratorArguments
{
    public const string ModelsName = "--models";
    public const string ModelBaseName = "--model-base";
    public const string PrefixName = "--prefix";
    public const string SuffixName = "--suffix";
    public const string OtherModelsNamespaceName = "--other-models-namespace";
    public const string ExtensionsNamespaceName = "--extensions-namespace";
    public const string OutputName = "--output";
    public const string PairName = "--pair";
    public const string LookupName = "--lookup";

    private static readonly HashSet<string> SingleValueNames =
    [
        ModelsName,
        ModelBaseName,
        PrefixName,
        SuffixName,
        OtherModelsNamespaceName,
        ExtensionsNamespaceName,
        OutputName,
        LookupName,
    ];

    /// <summary>
    /// The path of the DLL with the models, or null when only a lookup class is given.
    /// </summary>
    public string? ModelsAssemblyPath { get; init; }

    /// <summary>
    /// The full name of the class the models derive from, or null when there is no DLL with models.
    /// </summary>
    public string? ModelBaseClass { get; init; }

    /// <summary>
    /// The text put before the name of a model to name its other model.
    /// </summary>
    public required string Prefix { get; init; }

    /// <summary>
    /// The text put after the name of a model to name its other model, such as Db.
    /// </summary>
    public required string Suffix { get; init; }

    /// <summary>
    /// The namespace of the other models, such as FantasyInformator.Database.Models, or null when there is no DLL with
    /// models.
    /// </summary>
    public string? OtherModelsNamespace { get; init; }

    /// <summary>
    /// The namespace of the generated Map methods.
    /// </summary>
    public required string ExtensionsNamespace { get; init; }

    public required string OutputFolder { get; init; }

    /// <summary>
    /// The full name of each other model, by the full name of its model.
    /// </summary>
    public required IReadOnlyDictionary<string, string> ExplicitPairs { get; init; }

    /// <summary>
    /// The path of the source file of the lookup class, which holds a mapper one way per input, or null when there is
    /// none.
    /// </summary>
    public string? LookupPath { get; init; }

    /// <summary>
    /// Reads <paramref name="args"/> as pairs of a name and a value, where only <see cref="PairName"/> may repeat, and
    /// throws a <see cref="MapGeneratorException"/> when an argument is unknown, missing or written wrong, or when
    /// neither <see cref="ModelsName"/> nor <see cref="LookupName"/> is given.
    /// </summary>
    public static MapGeneratorArguments Parse(IEnumerable<string> args)
    {
        var values = new Dictionary<string, string>();
        var explicitPairs = new Dictionary<string, string>();
        var queue = new Queue<string>(args);

        while (queue.TryDequeue(out var name))
        {
            if (!queue.TryDequeue(out var value))
            {
                throw new MapGeneratorException($"{name} has no value.");
            }

            if (name == PairName)
            {
                AddExplicitPair(explicitPairs, value);
            }
            else
            {
                AddSingleValue(values, name, value);
            }
        }

        var modelsAssemblyPath = FindValueOrNull(values, ModelsName);
        var lookupPath = FindValueOrNull(values, LookupName);

        ThrowIfModelsAndLookupMissing(modelsAssemblyPath, lookupPath);

        return new()
        {
            ModelsAssemblyPath = modelsAssemblyPath,
            ModelBaseClass = modelsAssemblyPath is null ? null : FindRequiredValue(values, ModelBaseName),
            Prefix = values.GetValueOrDefault(PrefixName, string.Empty),
            Suffix = values.GetValueOrDefault(SuffixName, string.Empty),
            OtherModelsNamespace = modelsAssemblyPath is null
                ? null
                : FindRequiredValue(values, OtherModelsNamespaceName),
            ExtensionsNamespace = FindRequiredValue(values, ExtensionsNamespaceName),
            OutputFolder = FindRequiredValue(values, OutputName),
            ExplicitPairs = explicitPairs,
            LookupPath = lookupPath,
        };
    }

    private static void AddExplicitPair(Dictionary<string, string> explicitPairs, string value)
    {
        if (value.Split('=') is not [{ Length: > 0 } model, { Length: > 0 } otherModel])
        {
            throw new MapGeneratorException(
                $"{PairName} {value} is not written as Model=OtherModel, with the full name of both classes.");
        }

        if (!explicitPairs.TryAdd(model, otherModel))
        {
            throw new MapGeneratorException($"{PairName} is given more than once for {model}.");
        }
    }

    private static void AddSingleValue(Dictionary<string, string> values, string name, string value)
    {
        if (!SingleValueNames.Contains(name))
        {
            throw new MapGeneratorException($"{name} is not a known argument.");
        }

        if (!values.TryAdd(name, value))
        {
            throw new MapGeneratorException($"{name} is given more than once.");
        }
    }

    private static void ThrowIfModelsAndLookupMissing(string? modelsAssemblyPath, string? lookupPath)
    {
        if (modelsAssemblyPath is null && lookupPath is null)
        {
            throw new MapGeneratorException($"{ModelsName} or {LookupName} is required.");
        }
    }

    private static string FindRequiredValue(Dictionary<string, string> values, string name) =>
        FindValueOrNull(values, name) ?? throw new MapGeneratorException($"{name} is required.");

    private static string? FindValueOrNull(Dictionary<string, string> values, string name) =>
        values.TryGetValue(name, out var value) && value.Length > 0
            ? value
            : null;
}
