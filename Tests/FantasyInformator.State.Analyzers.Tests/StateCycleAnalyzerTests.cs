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
    private const string SendFromBToAAsStatement = "sender.Send(new AState.CallAction(), cancellationToken);";
    private const string SendFromBToAThroughVariable = "var send = sender.Send(new AState.CallAction(), cancellationToken); await send;";
    private const string SendFromBToAThroughDiscard = "await (_ = sender.Send(new AState.CallAction(), cancellationToken));";
    private const string SendFromBToAThroughOwnSender = "await ((IOwnSender)sender).Send(new AState.CallAction(), cancellationToken);";
    private const string SendFromBToAThroughNoSender = "await new Service().Send(new AState.CallAction(), cancellationToken);";
    private const string SendRequestThatIsNoAction = "await sender.Send(new RequestThatIsNoAction(), cancellationToken);";
    private const string SendActionOutsideStates = "await sender.Send(new ActionOutsideStates(), cancellationToken);";
    private const string NoSend = "await Task.CompletedTask;";

    private const string NoMember = "";
    private const string ClassThatIsNoHandlerAndSendsToA = """
            public class Service(ISender<ClientPipeline> sender)
            {
                public async Task RunAsync(CancellationToken cancellationToken) =>
                    await sender.Send(new AState.CallAction(), cancellationToken);
            }
        """;
    private const string ClassThatIsNoSender = """
            public class Service : IRequest
            {
                public Task Send(IAction action, CancellationToken cancellationToken) => Task.CompletedTask;
            }
        """;
    private const string InterfaceThatExtendsTheSender = """
            public interface IOwnSender : IMediator
            {
                ValueTask Send(IAction action, CancellationToken cancellationToken);
            }
        """;
    private const string RequestThatIsNoAction = """
            public record RequestThatIsNoAction : IRequest;
        """;

    private const string NoTypeOutsideStates = "";
    private const string HandlerOutsideStatesThatSendsToA = """
        public class HandlerOutsideStates(ISender<ClientPipeline> sender) : ActionHandler<BState.CallAction>
        {
            public override async ValueTask Handle(BState.CallAction request, CancellationToken cancellationToken)
            {
                await sender.Send(new AState.CallAction(), cancellationToken);
            }
        }
        """;
    private const string ActionOutsideStates = """
        public record ActionOutsideStates : IAction;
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

        TYPE_OUTSIDE_STATES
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

    /// <summary>
    /// Checks that nothing is reported when the send that would close the cycle is a statement of its own, without await.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheSendThatClosesTheCycleIsAStatementWithoutAwaitAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToAAsStatement, NoMember);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when the method Send that would close the cycle is in a class that is no sender.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheMethodSendIsInAClassThatIsNoSenderAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToAThroughNoSender, ClassThatIsNoSender);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when a handler waits for a request that is no action.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheSentRequestIsNoActionAsync()
    {
        var diagnostics = await RunAnalyzerAsync(NoSend, SendRequestThatIsNoAction, RequestThatIsNoAction);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when the handler that waits is not nested in a state.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheHandlerIsNotNestedInAStateAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, NoSend, NoMember, HandlerOutsideStatesThatSendsToA);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when the sent action is not nested in a state.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheSentActionIsNotNestedInAStateAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendActionOutsideStates, NoMember, ActionOutsideStates);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that nothing is reported when the source code has no reference to the mediator.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportNothing_WhenTheMediatorIsNotReferencedAsync()
    {
        var referencesWithoutMediator = References
            .Where(reference => Path.GetFileName(reference.Display) != "TimeWarp.Mediator.dll");

        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToA, NoMember, references: referencesWithoutMediator);

        Assert.IsEmpty(diagnostics);
    }

    /// <summary>
    /// Checks that both sends get an error when a send in the cycle is first kept in a variable and then waited for.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportBothSends_WhenASendIsKeptInAVariableAndThenWaitedForAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToAThroughVariable, NoMember);

        Assert.HasCount(2, diagnostics);
    }

    /// <summary>
    /// Checks that both sends get an error when a send in the cycle is assigned to a discard and still waited for.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportBothSends_WhenASendIsAssignedToADiscardAndStillWaitedForAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToAThroughDiscard, NoMember);

        Assert.HasCount(2, diagnostics);
    }

    /// <summary>
    /// Checks that both sends get an error when a send in the cycle goes through an interface that extends the sender.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportBothSends_WhenASendGoesThroughAnInterfaceThatExtendsTheSenderAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB, SendFromBToAThroughOwnSender, InterfaceThatExtendsTheSender);

        Assert.HasCount(2, diagnostics);
    }

    /// <summary>
    /// Checks that every send gets an error when a handler in the cycle waits for the other state twice.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportEverySend_WhenAHandlerInTheCycleWaitsForTheOtherStateTwiceAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToB + SendFromAToB, SendFromBToA, NoMember);

        Assert.HasCount(3, diagnostics);
    }

    /// <summary>
    /// Checks that only the send in the cycle gets an error when a state outside the cycle waits for a state in it.
    /// </summary>
    [TestMethod]
    public async Task Analyzer_ShouldReportOnlyTheSendInTheCycle_WhenAStateOutsideTheCycleWaitsForAStateInItAsync()
    {
        var diagnostics = await RunAnalyzerAsync(SendFromAToA, SendFromBToA, NoMember);

        Assert.HasCount(1, diagnostics);
    }

    /// <summary>
    /// Returns the errors that the analyzer reports on the source code with the given parts filled in.
    /// </summary>
    private async Task<ImmutableArray<Diagnostic>> RunAnalyzerAsync(
        string sendInA,
        string sendInB,
        string memberOfB,
        string typeOutsideStates = NoTypeOutsideStates,
        IEnumerable<MetadataReference>? references = null)
    {
        var source = SourceTemplate
            .Replace("SEND_IN_A", sendInA, StringComparison.Ordinal)
            .Replace("SEND_IN_B", sendInB, StringComparison.Ordinal)
            .Replace("MEMBER_OF_B", memberOfB, StringComparison.Ordinal)
            .Replace("TYPE_OUTSIDE_STATES", typeOutsideStates, StringComparison.Ordinal);
        var syntaxTree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
        var compilation = CSharpCompilation.Create(
            "DemoAssembly",
            [syntaxTree],
            references ?? References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var compilationWithAnalyzer = new CompilationWithAnalyzers(compilation, [new StateCycleAnalyzer()], options: null);
        var diagnostics = await compilationWithAnalyzer.GetAnalyzerDiagnosticsAsync(TestContext.CancellationToken);

        return [.. diagnostics.Where(diagnostic => diagnostic.Id == StateCycleAnalyzer.DiagnosticId)];
    }
}
