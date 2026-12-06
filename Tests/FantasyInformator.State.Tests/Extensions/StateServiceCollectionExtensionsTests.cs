using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.State.Extensions;
using FantasyInformator.State.LimitedCalls;
using FantasyInformator.State.Notices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FantasyInformator.State.Tests.Extensions;

/// <summary>
/// Tests <see cref="StateServiceCollectionExtensions"/>.
/// </summary>
[TestClass]
public class StateServiceCollectionExtensionsTests
{
    /// <summary>
    /// Checks that the notice board and the limited-call register are registered with their implementations.
    /// </summary>
    [TestMethod]
    [DataRow(typeof(INoticeBoard), typeof(NoticeBoard))]
    [DataRow(typeof(ILimitedCallRegister), typeof(LimitedCallRegister))]
    public void AddStateServices_ShouldRegisterTheService_WhenCalled(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection();

        _ = services.AddStateServices(new ConfigurationBuilder().Build());

        var descriptor = services.Single(service => service.ServiceType == serviceType);
        Assert.AreEqual(implementationType, descriptor.ImplementationType);
    }
}
