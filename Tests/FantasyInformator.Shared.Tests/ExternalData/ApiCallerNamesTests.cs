using FantasyInformator.Shared.ExternalData;

namespace FantasyInformator.Shared.Tests.ExternalData;

/// <summary>
/// Tests <see cref="ApiCallerNames"/>.
/// </summary>
[TestClass]
public sealed class ApiCallerNamesTests
{
    private ApiCallerNames _apiCallerNames = null!;

    /// <summary>
    /// Makes the object that finds the caller names.
    /// </summary>
    [TestInitialize]
    public void Initialize() => _apiCallerNames = new ApiCallerNames();

    /// <summary>
    /// Checks that the caller name of a method that returns imported data is in the list.
    /// </summary>
    [TestMethod]
    public void FindAllCallerNames_ShouldContainCallerName_WhenMethodReturnsImportedData()
    {
        var callerName = $"{typeof(TestService).FullName}.{nameof(TestService.GetImportedDataAsync)}";

        var callerNames = _apiCallerNames.FindAllCallerNames();

        Assert.Contains(callerName, callerNames);
    }

    /// <summary>
    /// Checks that the caller name of a method that returns other data is not in the list.
    /// </summary>
    [TestMethod]
    public void FindAllCallerNames_ShouldNotContainCallerName_WhenMethodReturnsOtherData()
    {
        var callerName = $"{typeof(TestService).FullName}.{nameof(TestService.GetListAsync)}";

        var callerNames = _apiCallerNames.FindAllCallerNames();

        Assert.DoesNotContain(callerName, callerNames);
    }

    /// <summary>
    /// A service with one method that returns imported data and one that returns a list.
    /// </summary>
    public sealed class TestService
    {
        /// <summary>
        /// Private, so nobody can create a TestService.
        /// </summary>
        private TestService()
        {
        }

        public static Task<ImportedData<string>?> GetImportedDataAsync() =>
            Task.FromResult<ImportedData<string>?>(null);

        public static Task<IReadOnlyList<string>> GetListAsync() =>
            Task.FromResult<IReadOnlyList<string>>([]);
    }
}
