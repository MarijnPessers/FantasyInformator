using System.Security.Claims;
using FantasyInformator.App.Circuits;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.App.Tests.Circuits;

/// <summary>
/// Tests <see cref="CircuitIdHandler"/>.
/// </summary>
[TestClass]
public class CircuitIdHandlerTests
{
    private const string Address = "https://test.example/";

    private TestApplication _application = null!;

    /// <summary>
    /// The object that holds the circuit, of an internal class of Blazor.
    /// </summary>
    private object _circuitHost = null!;

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Starts the application and makes a circuit in it.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _application = new TestApplication();
        _circuitHost = CreateCircuitHost();
    }

    /// <summary>
    /// Disposes the circuit and stops the application.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup()
    {
        await ((IAsyncDisposable)_circuitHost).DisposeAsync();
        await _application.DisposeAsync();
    }

    /// <summary>
    /// Checks that the ID of the opened circuit is kept.
    /// </summary>
    [TestMethod]
    public async Task OnCircuitOpenedAsync_ShouldKeepTheCircuitId_WhenCircuitOpensAsync()
    {
        var circuit = (Circuit)GetPropertyValue(_circuitHost, "Circuit");
        var circuitIdHandler = new CircuitIdHandler();

        await circuitIdHandler.OnCircuitOpenedAsync(circuit, TestContext.CancellationToken);

        Assert.AreEqual(circuit.Id, circuitIdHandler.CircuitId);
    }

    /// <summary>
    /// Makes the object that holds the circuit, through reflection because Blazor's own classes for it are internal.
    /// </summary>
    private object CreateCircuitHost()
    {
        var factoryType = GetBlazorServerType("Circuits.ICircuitFactory");
        var factory = _application.Services.GetRequiredService(factoryType);
        var noComponents = Array.CreateInstance(GetBlazorServerType("ComponentDescriptor"), 0);

        var circuitHostTask = factoryType.GetMethod("CreateCircuitHostAsync")!.Invoke(
            factory,
            [noComponents, CreateClient(), Address, Address, new ClaimsPrincipal(), null, null])!;

        return GetPropertyValue(circuitHostTask, "Result");
    }

    /// <summary>
    /// Returns the value of a public property by its name.
    /// </summary>
    private static object GetPropertyValue(object instance, string propertyName) =>
        instance.GetType().GetProperty(propertyName)!.GetValue(instance)!;

    /// <summary>
    /// Returns a class or interface of Blazor Server by its name.
    /// </summary>
    private static Type GetBlazorServerType(string name) =>
        typeof(Circuit).Assembly.GetType($"Microsoft.AspNetCore.Components.Server.{name}", throwOnError: true)!;

    /// <summary>
    /// Makes the connection to a browser, with a stand-in that sends nothing.
    /// </summary>
    private static object CreateClient() =>
        Activator.CreateInstance(
            GetBlazorServerType("Circuits.CircuitClientProxy"),
            Substitute.For<ISingleClientProxy>(),
            "TestConnectionId")!;
}
