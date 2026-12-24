using Bunit;
using FantasyInformator.State.Store;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TimeWarp.Mediator;
using TimeWarp.State;

namespace FantasyInformator.App.Tests;

/// <summary>
/// Adds the store with the states to the context that renders a component.
/// </summary>
public static class BunitContextExtensions
{
    extension(BunitContext context)
    {
        /// <summary>
        /// Adds the store with the states and returns it; no service can be added after this.
        /// </summary>
        public IStore AddStore(ISender<ClientPipeline> sender)
        {
            _ = context.Services.AddSingleton(sender);
            _ = context.Services.AddSingleton(Substitute.For<IPublisher<ClientPipeline>>());
            _ = context.Services.AddTimeWarpState(x => x.Assemblies = [typeof(ApplicationState).Assembly]);
            _ = context.Services.AddTimeWarpStateBlazor();
            context.SetRendererInfo(new RendererInfo("TestRenderer", isInteractive: true));

            return context.Services.GetRequiredService<IStore>();
        }
    }
}
