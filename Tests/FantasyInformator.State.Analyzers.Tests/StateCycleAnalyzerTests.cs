using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace FantasyInformator.State.Analyzers.Tests;

/// <summary>
/// Tests <see cref="StateCycleAnalyzer"/> on source code that holds two states, <c>AState</c> and <c>BState</c>.
/// </summary>
[TestClass]
public class StateCycleAnalyzerTests
{
    private const string SendFromAToB = "await sender.Send(new BState.CallAction(), cancellationToken);";
    private const string SendFromBToA = "await sender.Send(new AState.CallAction(), cancellationToken);";
    private const string SendFromAToA = "await sender.Send(new AState.CallAction(), cancellationToken);";
    private const string SendFromBToAWithoutWaiting = "_ = sender.Send(new AState.CallAction(), cancellationToken).AsTask();";
    private const string NoSend = "await Task.CompletedTask;";

    private const string NoMember = "";
    private const string ClassThatIsNoHandlerAndSendsToA = """
            public class Service(ISender<ClientPipeline> sender)
            {
                public async Task RunAsync(CancellationToken cancellationToken) =>
                    await sender.Send(new AState.CallAction(), cancellationToken);
            }
        """;

    private const string SourceTemplate = """
        using System.Threading;
        using System.Threading.Tasks;
        using TimeWarp.Mediator;
        using TimeWarp.State;

        public sealed partial class AState : State<AState>
        {
            public override void Initialize() { }

            public record CallAction : IAction;

            public class CallHandler(ISender<ClientPipeline> sender) : ActionHandler<CallAction>
            {
                public override async ValueTask Handle(CallAction request, CancellationToken cancellationToken)
                {
                    SEND_IN_A
                }
            }
        }

        public sealed partial class BState : State<BState>
        {
            public override void Initialize() { }

            public record CallAction : IAction;

            public class CallHandler(ISender<ClientPipeline> sender) : ActionHandler<CallAction>
            {
                public override async ValueTask Handle(CallAction request, CancellationToken cancellationToken)
                {
                    SEND_IN_B
                }
            }

        MEMBER_OF_B
        }
        """;

    private static readonly ImmutableArray<MetadataReference> References =
    [
        .. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path)),
    ];

    public TestContext TestContext { get; set; } = null!;

    /// <summary>
    /// Checks that both sends get an error when the handler of each state waits for an action on the other state.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportBothSends_WhenTwoStatesWaitForEachOtherAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToA, NoMember);

        Assert.HasCount(2, diagnostics);
    }

    /// <summary>
    /// Checks that the send gets an error when the handler of a state waits for an action on its own state.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportTheSend_WhenAStateWaitsForAnActionOnItselfAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToA, NoSend, NoMember);

        Assert.HasCount(1, diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when one state waits for another and not the other way round.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheStatesDoNotWaitForEachOtherInACycleAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, NoSend, NoMember);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when the send that would close the cycle is not waited for.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheSendThatClosesTheCycleIsNotWaitedForAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToAWithoutWaiting, NoMember);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when the send that would close the cycle is in a class that is no handler.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheSendThatClosesTheCycleIsInAClassThatIsNoHandlerAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, NoSend, ClassThatIsNoHandlerAndSendsToA);

        Assert.IsEmpty(diagnostics);
    }

    private async Task<ImmutableArray<Diagnostic>> RunAnalyzerAsync(string sendInA, string sendInB, string memberOfB)
    {
        var source = SourceTemplate
            .Replace("SEND_IN_A", sendInA, StringComparison.Ordinal)
            .Replace("SEND_IN_B", sendInB, StringComparison.Ordinal)
            .Replace("MEMBER_OF_B", memberOfB, StringComparison.Ordinal);
        var syntaxTree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
        var compilation = CSharpCompilation.Create(
            "DemoAssembly",
            [syntaxTree],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var compilationWithAnalyzer = new CompilationWithAnalyzers(compilation, [new StateCycleAnalyzer()], options: null);
        var diagnostics = await compilationWithAnalyzer.GetAnalyzerDiagnosticsAsync(TestContext.CancellationToken);

        return [.. diagnostics.Where(diagnostic => diagnostic.Id == StateCycleAnalyzer.DiagnosticId)];
    }
}
