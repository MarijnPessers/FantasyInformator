using System.Reflection;
using FantasyInformator.Tool.MapGenerator;

try
{
    var arguments = MapGeneratorArguments.Parse(args);
    Dictionary<string, string> files = [];

    if (arguments.ModelsAssemblyPath is not null)
    {
        var mapMethods = MapMethods.Find(Assembly.LoadFrom(arguments.ModelsAssemblyPath), arguments);
        AddFiles(files, GeneratedFiles.Create(mapMethods, arguments.ExtensionsNamespace));
    }

    if (arguments.LookupPath is not null)
    {
        var lookupClass = LookupClass.Read(await File.ReadAllTextAsync(arguments.LookupPath));
        AddFiles(files, GeneratedFiles.Create(lookupClass, arguments.ExtensionsNamespace));
    }

    GeneratedFolder.Update(arguments.OutputFolder, files);

    return 0;
}
catch (MapGeneratorException exception)
{
    await Console.Error.WriteLineAsync(exception.Message);

    return 1;
}

static void AddFiles(Dictionary<string, string> files, IReadOnlyDictionary<string, string> newFiles)
{
    foreach (var (fileName, source) in newFiles)
    {
        if (!files.TryAdd(fileName, source))
        {
            throw new MapGeneratorException(
                $"{fileName} would be written for both the models and the lookup class.");
        }
    }
}
