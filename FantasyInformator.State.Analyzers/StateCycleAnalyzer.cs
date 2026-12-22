using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using StateWait = (Microsoft.CodeAnalysis.INamedTypeSymbol WaitingState, Microsoft.CodeAnalysis.INamedTypeSymbol AwaitedState, Microsoft.CodeAnalysis.Location SendLocation);

namespace FantasyInformator.State.Analyzers;

/// <summary>
/// Reports an error on each action a handler sends and waits for when that wait is part of a cycle between states, because a state stays locked while its handler waits.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StateCycleAnalyzer : DiagnosticAnalyzer
{
    /// <summary>
    /// The ID of the error that this analyzer reports.
    /// </summary>
    public const string DiagnosticId = "FIS0001";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        "States wait for each other in a cycle",
        "State '{0}' waits for an action on state '{1}', and that wait leads back to '{0}'. States that wait for each other in a cycle hang on the state lock.",
        "Design",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "A handler that sends an action and waits for it keeps its own state locked meanwhile, so states must never wait for each other in a cycle of any length. A send that is not waited for, such as '_ = sender.Send(...).AsTask()', is not counted.",
        customTags: WellKnownDiagnosticTags.CompilationEnd);

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(StartAnalysis);
    }

    private static void StartAnalysis(CompilationStartAnalysisContext context)
    {
        var actionInterface = context.Compilation.GetTypeByMetadataName("TimeWarp.Mediator.IAction")
            ?? context.Compilation.GetTypeByMetadataName("TimeWarp.State.IAction");
        var handlerInterface = context.Compilation.GetTypeByMetadataName("TimeWarp.Mediator.IRequestHandler`1");
        var stateInterface = context.Compilation.GetTypeByMetadataName("TimeWarp.State.IState");

        if (actionInterface is null || handlerInterface is null || stateInterface is null)
        {
            return;
        }

        var waits = new ConcurrentBag<StateWait>();
        context.RegisterOperationAction(
            operationContext => CollectWait(operationContext, actionInterface, handlerInterface, stateInterface, waits),
            OperationKind.Invocation);
        context.RegisterCompilationEndAction(endContext => ReportCycles(endContext, waits));
    }

    private static void CollectWait(
        OperationAnalysisContext context,
        INamedTypeSymbol actionInterface,
        INamedTypeSymbol handlerInterface,
        INamedTypeSymbol stateInterface,
        ConcurrentBag<StateWait> waits)
    {
        var invocation = (IInvocationOperation)context.Operation;

        if (invocation.TargetMethod.Name != "Send"
            || !IsSender(invocation.TargetMethod.ContainingType)
            || IsSentWithoutWaiting(invocation))
        {
            return;
        }

        var handlerType = context.ContainingSymbol.ContainingType;
        var sentActionType = FindSentActionType(invocation, actionInterface);

        if (handlerType is null || sentActionType is null || !Implements(handlerType, handlerInterface))
        {
            return;
        }

        var waitingState = FindState(handlerType, stateInterface);
        var awaitedState = FindState(sentActionType, stateInterface);

        if (waitingState is not null && awaitedState is not null)
        {
            waits.Add((waitingState, awaitedState, invocation.Syntax.GetLocation()));
        }
    }

    private static void ReportCycles(CompilationAnalysisContext context, ConcurrentBag<StateWait> waits)
    {
        var awaitedStatesByWaitingState = new Dictionary<INamedTypeSymbol, HashSet<INamedTypeSymbol>>(SymbolEqualityComparer.Default);

        foreach (var (waitingState, awaitedState, _) in waits)
        {
            if (awaitedStatesByWaitingState.TryGetValue(waitingState, out var awaitedStates))
            {
                _ = awaitedStates.Add(awaitedState);
            }
            else
            {
                awaitedStatesByWaitingState[waitingState] = [with(SymbolEqualityComparer.Default), awaitedState];
            }
        }

        foreach (var (waitingState, awaitedState, sendLocation) in waits)
        {
            if (CanReach(awaitedStatesByWaitingState, awaitedState, waitingState))
            {
                context.ReportDiagnostic(Diagnostic.Create(Rule, sendLocation, waitingState.Name, awaitedState.Name));
            }
        }
    }

    private static bool IsSender(INamedTypeSymbol type) =>
        IsSenderType(type) || type.AllInterfaces.Any(IsSenderType);

    private static bool IsSentWithoutWaiting(IInvocationOperation invocation)
    {
        var send = invocation.Parent is IInvocationOperation { TargetMethod.Name: "AsTask" } asTask ? asTask : invocation;

        return send.Parent is IExpressionStatementOperation
            or ISimpleAssignmentOperation { Target: IDiscardOperation, Parent: IExpressionStatementOperation };
    }

    private static INamedTypeSymbol? FindSentActionType(IInvocationOperation invocation, INamedTypeSymbol actionInterface) =>
        invocation.Arguments
            .Select(argument => FindValueBeforeConversion(argument.Value).Type)
            .OfType<INamedTypeSymbol>()
            .FirstOrDefault(type => Implements(type, actionInterface));

    private static bool Implements(INamedTypeSymbol type, INamedTypeSymbol interfaceType) =>
        type.AllInterfaces.Any(candidate => SymbolEqualityComparer.Default.Equals(candidate.OriginalDefinition, interfaceType));

    private static INamedTypeSymbol? FindState(INamedTypeSymbol type, INamedTypeSymbol stateInterface)
    {
        for (var current = type; current is not null; current = current.ContainingType)
        {
            if (Implements(current, stateInterface))
            {
                return current;
            }
        }

        return null;
    }

    private static bool CanReach(
        Dictionary<INamedTypeSymbol, HashSet<INamedTypeSymbol>> awaitedStatesByWaitingState,
        INamedTypeSymbol startState,
        INamedTypeSymbol targetState)
    {
        var visitedStates = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        var pendingStates = new Stack<INamedTypeSymbol>();
        pendingStates.Push(startState);

        while (pendingStates.Count > 0)
        {
            var state = pendingStates.Pop();

            if (SymbolEqualityComparer.Default.Equals(state, targetState))
            {
                return true;
            }

            if (visitedStates.Add(state) && awaitedStatesByWaitingState.TryGetValue(state, out var awaitedStates))
            {
                foreach (var awaitedState in awaitedStates)
                {
                    pendingStates.Push(awaitedState);
                }
            }
        }

        return false;
    }

    private static bool IsSenderType(INamedTypeSymbol type) =>
        type.ContainingNamespace?.ToDisplayString() == "TimeWarp.Mediator"
        && type.Name is "ISender" or "IMediator";

    private static IOperation FindValueBeforeConversion(IOperation value)
    {
        while (value is IConversionOperation conversion)
        {
            value = conversion.Operand;
        }

        return value;
    }
}
