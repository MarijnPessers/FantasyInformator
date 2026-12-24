namespace FantasyInformator.Tool.MapGenerator.Tests;

/// <summary>
/// Tests the class Program.
/// </summary>
[TestClass]
public class ProgramTests
{
    /// <summary>
    /// Checks that an unknown argument makes the program return 1.
    /// </summary>
    [TestMethod]
    public void Main_ShouldReturnOne_WhenArgumentIsUnknown()
    {
        string[] args = ["--colour", "Blue"];

        var result = typeof(MapGeneratorArguments).Assembly.EntryPoint!.Invoke(null, [args]);

        Assert.AreEqual<object?>(1, result);
    }
}
