using FantasyInformator.Database.Extensions;
using FantasyInformator.Database.Services;
using FantasyInformator.Database.Services.Administration;
using FantasyInformator.Database.Services.FantasyTeams;
using FantasyInformator.Database.Services.Leagues;
using FantasyInformator.Database.Services.Players;
using FantasyInformator.Database.Settings;
using FantasyInformator.Shared.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Database.Tests.Extensions;

/// <summary>
/// Tests <see cref="DatabaseServiceCollectionExtensions"/>.
/// </summary>
[TestClass]
public class DatabaseServiceCollectionExtensionsTests
{
    /// <summary>
    /// Checks that each database service is registered with its implementation.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(IDatabaseWriteService), typeof(DatabaseWriteService))]
    [DataRow(typeof(IDatabaseReadService), typeof(DatabaseReadService))]
    [DataRow(typeof(IDatabaseWakeUpService), typeof(DatabaseWakeUpService))]
    [DataRow(typeof(ILastApiCallService), typeof(LastApiCallService))]
    [DataRow(typeof(IImportedDataWriteService), typeof(ImportedDataWriteService))]
    [DataRow(typeof(IImportedDataService), typeof(ImportedDataService))]
    [DataRow(typeof(IFantasyTeamService), typeof(FantasyTeamService))]
    [DataRow(typeof(ILeagueInstanceService), typeof(LeagueInstanceService))]
    [DataRow(typeof(ILeagueService), typeof(LeagueService))]
    [DataRow(typeof(IOwnerService), typeof(OwnerService))]
    [DataRow(typeof(IPlayerService), typeof(PlayerService))]
    public void AddDatabaseServices_ShouldRegisterTheService_WhenCalled(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection();

        _ = services.AddDatabaseServices();

        var descriptor = services.Single(service => service.ServiceType == serviceType);
        Assert.AreEqual(implementationType, descriptor.ImplementationType);
    }

    /// <summary>
    /// Checks that reading the settings gives a validation error when the connection string is missing.
    /// </summary>
    [TestMethod]
    public void AddDatabaseOptions_ShouldGiveValidationError_WhenConnectionStringAppIsMissing()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        _ = services.AddDatabaseOptions(configuration);
        using var serviceProvider = services.BuildServiceProvider();

        _ = Assert.ThrowsExactly<OptionsValidationException>(
            () => _ = serviceProvider.GetRequiredService<IOptions<DatabaseSettings>>().Value);
    }
}
