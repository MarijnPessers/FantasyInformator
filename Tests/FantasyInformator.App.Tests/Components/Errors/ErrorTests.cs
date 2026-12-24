using System.Diagnostics;
using System.Runtime.CompilerServices;
using Bunit;
using FantasyInformator.App.Components.Errors;
using FantasyInformator.App.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace FantasyInformator.App.Tests.Components.Errors;

/// <summary>
/// Tests <see cref="Error"/>.
/// </summary>
[TestClass]
public class ErrorTests
{
    private const string ExceptionText = "System.InvalidOperationException: TestException";

    private BunitContext _context = null!;

    /// <summary>
    /// Makes the context that renders the component, with a stand-in notice board.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _context = new BunitContext();
        _ = _context.Services.AddSingleton(Substitute.For<INoticeBoard>());
    }

    /// <summary>
    /// Disposes the context that renders the component.
    /// </summary>
    [TestCleanup]
    public async Task Cleanup() =>
        await _context.DisposeAsync();

    /// <summary>
    /// Checks that the header, message, created time, exception and data of the notice show.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowNotice_WhenNoticeIsGiven()
    {
        var notice = CreateNotice(new InvalidOperationException("TestException"));

        var component = _context.Render<Error>(x => x.Add(y => y.Notice, notice));

        Assert.AreEqual("TestHeader", component.Find("h1").TextContent);
        Assert.AreEqual("TestMessage", component.Find("h2").TextContent);
        Assert.Contains("2026-01-02 03:04:05Z", component.Find("dl").TextContent);
        var blocks = component.FindAll("pre").Select(x => x.TextContent).ToList();
        Assert.Contains(ExceptionText, blocks);
        Assert.Contains("TestData", blocks);
    }

    /// <summary>
    /// Checks that the default header and message show.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowDefaultTexts_WhenNoNoticeIsGiven()
    {
        var component = _context.Render<Error>();

        Assert.AreEqual(Texts.ErrorHeader, component.Find("h1").TextContent);
        Assert.AreEqual(Texts.ErrorMessage, component.Find("h2").TextContent);
    }

    /// <summary>
    /// Checks that the unhandled exception of the request shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowExceptionOfRequest_WhenNoNoticeIsGiven()
    {
        HttpContext httpContext = new DefaultHttpContext();
        httpContext.Features.Set<IExceptionHandlerFeature>(
            new ExceptionHandlerFeature { Error = new InvalidOperationException("TestException") });

        var component = _context.Render<Error>(x => x.AddCascadingValue(httpContext));

        Assert.AreEqual(ExceptionText, component.Find("pre").TextContent);
    }

    /// <summary>
    /// Checks that no exception shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldHideException_WhenNoticeHasNoException()
    {
        var component = _context.Render<Error>(x => x.Add(y => y.Notice, CreateNotice(exception: null)));

        Assert.DoesNotContain(
            Texts.ErrorExceptionLabel,
            component.FindAll("h3").Select(x => x.TextContent).ToList());
    }

    /// <summary>
    /// Checks that no exception shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldHideException_WhenRequestHasNoException()
    {
        HttpContext httpContext = new DefaultHttpContext();

        var component = _context.Render<Error>(x => x.AddCascadingValue(httpContext));

        Assert.IsEmpty(component.FindAll("pre"));
    }

    /// <summary>
    /// Checks that the trace ID and the name of the action that made the notice show.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowTraceIdAndActionName_WhenNoticeWasMadeDuringAction()
    {
        using var activity = new Activity("TestActionName").Start();
        var notice = CreateNotice(exception: null);

        var component = _context.Render<Error>(x => x.Add(y => y.Notice, notice));

        Assert.AreEqual(activity.TraceId.ToString(), component.Find("dl code").TextContent);
        Assert.Contains("TestActionName", component.Find("dl").TextContent);
    }

    /// <summary>
    /// Checks that the ID of the running activity shows.
    /// </summary>
    [TestMethod]
    public void Render_ShouldShowActivityId_WhenNoNoticeIsGiven()
    {
        using var activity = new Activity("TestActivityName").Start();

        var component = _context.Render<Error>();

        Assert.AreEqual(activity.Id, component.Find("dl code").TextContent);
    }

    /// <summary>
    /// Checks that there is no exception text.
    /// </summary>
    [TestMethod]
    public void ExceptionText_ShouldBeNull_WhenThereIsNoException()
    {
        var component = _context.Render<Error>();

        Assert.IsNull(GetExceptionText(component.Instance));
    }

    /// <summary>
    /// Makes a critical notice with a fixed created time and data.
    /// </summary>
    private static Notice CreateNotice(Exception? exception) =>
        new(NoticeLevel.Critical, "TestHeader", "TestMessage", ShowToUser: true, exception)
        {
            CreatedUtc = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc),
            Data = "TestData",
        };

    /// <summary>
    /// Returns the private property ExceptionText, which the page doesn't read when there is no exception.
    /// </summary>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_ExceptionText")]
    private static extern string? GetExceptionText(Error error);
}
