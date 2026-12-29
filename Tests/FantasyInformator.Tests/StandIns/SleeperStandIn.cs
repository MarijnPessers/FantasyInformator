using System.Net;
using System.Text;
using RichardSzalay.MockHttp;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// A stand-in for the web API, which gives the same set answer to every call.
/// </summary>
public sealed class SleeperStandIn : IDisposable
{
    public const string BaseUrl = "https://test.example/v1/";

    private const string JsonMediaType = "application/json";

    private static readonly string[] Paths = ["players/nfl", "state/nfl"];

    private readonly MockHttpMessageHandler _mockHttp = new();
    private readonly CancellationTokenSource _callerCancellation = new();
    private readonly TaskCompletionSource _answerRelease = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private Func<Task<HttpResponseMessage>> _createAnswer =
        () => throw new InvalidOperationException("The test set no answer.");

    private int _callCount;

    /// <summary>
    /// Makes the stand-in without an answer.
    /// </summary>
    public SleeperStandIn()
    {
        foreach (var path in Paths)
        {
            _mockHttp.When(HttpMethod.Get, $"{BaseUrl}{path}").Respond(AnswerAsync);
        }
    }

    /// <summary>
    /// Takes the web calls of an HTTP client.
    /// </summary>
    public HttpMessageHandler MessageHandler => _mockHttp;

    /// <summary>
    /// The token of the caller, which can be cancelled during the web call.
    /// </summary>
    public CancellationToken CallerToken => _callerCancellation.Token;

    /// <summary>
    /// The number of web calls made.
    /// </summary>
    public int CallCount => Volatile.Read(ref _callCount);

    /// <summary>
    /// The time of the last web call, or null when none is made.
    /// </summary>
    public DateTime? CalledAtUtc { get; private set; }

    /// <summary>
    /// Sets an answer with a text.
    /// </summary>
    public void SetAnswer(string answerText) =>
        _createAnswer = () => Task.FromResult(CreateResponse(answerText));

    /// <summary>
    /// Sets an answer with a text that arrives only when the test lets it.
    /// </summary>
    public void SetAnswerThatWaits(string answerText) =>
        _createAnswer = async () =>
        {
            await _answerRelease.Task;

            return CreateResponse(answerText);
        };

    /// <summary>
    /// Sets an answer with a status outside the 200 range.
    /// </summary>
    public void SetFailedStatus() =>
        _createAnswer = () => Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));

    /// <summary>
    /// Makes the web call throw what an HTTP client throws after its timeout.
    /// </summary>
    public void SetTimeout() =>
        _createAnswer = () => throw new TaskCanceledException("TestTimeout", new TimeoutException());

    /// <summary>
    /// Makes the web call throw what an HTTP client throws without internet.
    /// </summary>
    public void SetNoConnection() =>
        _createAnswer = () => throw new HttpRequestException("TestNoConnection");

    /// <summary>
    /// Makes the caller be cancelled while the web call runs.
    /// </summary>
    public void SetCancelledCall() =>
        _createAnswer = async () =>
        {
            await _callerCancellation.CancelAsync();

            throw new OperationCanceledException(_callerCancellation.Token);
        };

    /// <summary>
    /// Lets the answer that waits arrive.
    /// </summary>
    public void ReleaseAnswer() => _ = _answerRelease.TrySetResult();

    /// <inheritdoc/>
    public void Dispose()
    {
        // Lets a call that still waits end, so it doesn't keep the lock that the other tests need.
        ReleaseAnswer();
        _mockHttp.Dispose();
        _callerCancellation.Dispose();
    }

    /// <summary>
    /// Counts the web call and gives the set answer.
    /// </summary>
    private Task<HttpResponseMessage> AnswerAsync()
    {
        CalledAtUtc = DateTime.UtcNow;
        _ = Interlocked.Increment(ref _callCount);

        return _createAnswer();
    }

    /// <summary>
    /// Makes an answer with status 200 and a text.
    /// </summary>
    private static HttpResponseMessage CreateResponse(string answerText) =>
        new(HttpStatusCode.OK) { Content = new StringContent(answerText, Encoding.UTF8, JsonMediaType) };
}
