using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Files;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;
using FantasyInformator.Shared.Settings;
using Microsoft.Extensions.Options;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that has limited calls, which may only be made once per timespan.
/// </summary>
public abstract class LimitedCallService(
    IOptions<SharedSettings> sharedSettings,
    ILimitedCallRegister limitedCallRegister,
    ITextFileWriter textFileWriter,
    INoticeBoard noticeBoard) : ExternalDataService(noticeBoard)
{
    private static readonly CompositeFormat LimitedCallTooSoonFormat =
        CompositeFormat.Parse(Texts.LimitedCallTooSoonMessage);

    private static readonly CompositeFormat LimitedCallDataWriteFailedFormat =
        CompositeFormat.Parse(Texts.LimitedCallDataWriteFailedMessage);

    /// <inheritdoc/>
    protected override async Task<(TRaw? Data, DateTime Timestamp)?> GetDataAsync<TRaw>(
        Func<CancellationToken, Task<TRaw>> externalCall,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
        where TRaw : default
    {
        var callName = CreateCallName(methodName);
        var limitedCallAttribute = FindLimitedCallAttribute(methodName);

        if (limitedCallAttribute is not null)
        {
            if (!limitedCallRegister.TryGetLastCallTime(callName, out var lastCallUtc))
            {
                throw new LimitedCallException(callName, $"The last-call time of {callName} isn't known yet.");
            }

            var timeSinceLastCall = DateTime.UtcNow - lastCallUtc;

            if (timeSinceLastCall < limitedCallAttribute.Timeout)
            {
                var timeLeft = TimeSpan.FromSeconds(
                    Math.Ceiling((limitedCallAttribute.Timeout - timeSinceLastCall).TotalSeconds));

                PinNotice(new Notice(
                    NoticeLevel.Warning,
                    Texts.LimitedCallTooSoonHeader,
                    string.Format(CultureInfo.CurrentCulture, LimitedCallTooSoonFormat, callName, timeLeft),
                    ShowToUser: true,
                    Exception: null));

                return null;
            }
        }

        var result = await base.GetDataAsync(externalCall, cancellationToken, methodName);

        return limitedCallAttribute is null || result is null
            ? result
            : await WriteDataFileAsync(callName, result.Value, cancellationToken);
    }

    /// <summary>
    /// Returns the <see cref="LimitedCallAttribute"/> of the public method of this service named
    /// <paramref name="methodName"/>, or <see langword="null"/> when that method has none.
    /// </summary>
    private LimitedCallAttribute? FindLimitedCallAttribute(string methodName) =>
        GetType()
            .GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public)
            .Where(method => method.Name == methodName)
            .Select(method => method.GetCustomAttribute<LimitedCallAttribute>(inherit: false))
            .FirstOrDefault(limitedCallAttribute => limitedCallAttribute is not null);

    /// <summary>
    /// Writes the data of a limited call to its file, <c>&lt;call name&gt;.json</c> in the limited-call data folder, and
    /// adds the call name to the limited calls with unsaved data. Returns <paramref name="result"/>. When the write
    /// fails, it pins a critical notice that holds the JSON in its data and returns <see langword="null"/>.
    /// </summary>
    private async Task<(TRaw? Data, DateTime Timestamp)?> WriteDataFileAsync<TRaw>(
        string callName,
        (TRaw? Data, DateTime Timestamp) result,
        CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(new LimitedCallFile<TRaw>(result.Timestamp, result.Data));
        var path = Path.Combine(sharedSettings.Value.LimitedCallDataFolder, $"{callName}.json");

        try
        {
            await textFileWriter.WriteAsync(path, json, cancellationToken);
        }
        catch (IOException exception)
        {
            PinDataWriteFailed(callName, path, json, exception);

            return null;
        }
        catch (UnauthorizedAccessException exception)
        {
            PinDataWriteFailed(callName, path, json, exception);

            return null;
        }

        limitedCallRegister.AddLimitedCallWithUnsavedData(callName);

        return result;
    }

    private void PinDataWriteFailed(string callName, string path, string json, Exception exception) =>
        PinNotice(new Notice(
            NoticeLevel.Critical,
            Texts.LimitedCallDataWriteFailedHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallDataWriteFailedFormat, callName, path),
            ShowToUser: true,
            exception)
        {
            Data = json,
        });
}
