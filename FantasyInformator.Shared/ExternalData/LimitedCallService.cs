using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Attributes;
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
    private static readonly CompositeFormat LimitedCallAttributeMissingFormat =
        CompositeFormat.Parse(Texts.LimitedCallAttributeMissingMessage);

    private static readonly CompositeFormat LimitedCallTooSoonFormat =
        CompositeFormat.Parse(Texts.LimitedCallTooSoonMessage);

    private static readonly CompositeFormat LimitedCallDataWriteFailedFormat =
        CompositeFormat.Parse(Texts.LimitedCallDataWriteFailedMessage);

    private static readonly CompositeFormat LimitedCallDataDeleteFailedFormat =
        CompositeFormat.Parse(Texts.LimitedCallDataDeleteFailedMessage);

    /// <summary>
    /// Deletes the data file of a limited call and, when that worked, removes the call from those with unsaved data.
    /// </summary>
    /// <param name="callerName">The caller name of the limited call; <see langword="null"/> when it is no limited call,
    /// so there is nothing to delete.</param>
    public void CleanUpLimitedCallData(string? callerName)
    {
        if (callerName is not null && DeleteDataFile(callerName))
        {
            limitedCallRegister.RemoveLimitedCallWithUnsavedData(callerName);
        }
    }

    /// <inheritdoc/>
    protected override async Task<ImportedData<TModel>?> GetDataAsync<TExternalModel, TModel>(
        Func<CancellationToken, Task<string>> externalCall,
        Func<string, IReadOnlyList<TExternalModel>> convertRawData,
        Func<IReadOnlyList<TExternalModel>, IReadOnlyList<TModel>> mapExternalModels,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
    {
        if (FindRequiredLimitedCallerInformation(methodName) is not { } limitedCallerInformation
            || IsCalledTooSoon(limitedCallerInformation))
        {
            return null;
        }

        var callerName = limitedCallerInformation.CallerName;
        var rawData = await GetRawDataAsync(externalCall, callerName, cancellationToken);

        return rawData is null
            || !await WriteDataFileAsync(callerName, rawData, cancellationToken)
            || ConvertRawData(rawData, convertRawData, callerName) is not { } importedData
            ? null
            : MapImportedData(importedData, mapExternalModels, callerName, limitedCallerName: callerName);
    }

    /// <summary>
    /// Deletes the data file of a limited call, and returns false with a Warning notice pinned when that fails.
    /// </summary>
    private bool DeleteDataFile(string callerName)
    {
        var path = Path.Combine(sharedSettings.Value.LimitedCallDataFolder, $"{callerName}.json");

        try
        {
            textFileWriter.Delete(path);

            return true;
        }
        catch (IOException exception)
        {
            PinDataDeleteFailed(callerName, path, exception);

            return false;
        }
        catch (UnauthorizedAccessException exception)
        {
            PinDataDeleteFailed(callerName, path, exception);

            return false;
        }
    }

    /// <summary>
    /// Returns the limited call of <paramref name="methodName"/>; pins a Critical notice when it has no attribute.
    /// </summary>
    private (string CallerName, TimeSpan Timeout)? FindRequiredLimitedCallerInformation(string methodName)
    {
        if (FindLimitedCallerInformation(methodName) is { } limitedCallerInformation)
        {
            return limitedCallerInformation;
        }

        PinNotice(new Notice(
            NoticeLevel.Critical,
            Texts.LimitedCallAttributeMissingHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallAttributeMissingFormat, DefineCallerName(methodName)),
            ShowToUser: true,
            Exception: null));

        return null;
    }

    /// <summary>
    /// Returns whether <paramref name="limitedCallerInformation"/>'s timeout hasn't passed; throws without a last call.
    /// </summary>
    private bool IsCalledTooSoon((string CallerName, TimeSpan Timeout) limitedCallerInformation)
    {
        var callerName = limitedCallerInformation.CallerName;

        if (!limitedCallRegister.TryGetLastCallTime(callerName, out var lastCallUtc))
        {
            throw new LimitedCallException(callerName, $"The last-call time of {callerName} isn't known yet.");
        }

        var timeSinceLastCall = DateTime.UtcNow - lastCallUtc;

        if (timeSinceLastCall >= limitedCallerInformation.Timeout)
        {
            return false;
        }

        var timeLeft = TimeSpan.FromSeconds(
            Math.Ceiling((limitedCallerInformation.Timeout - timeSinceLastCall).TotalSeconds));

        PinNotice(new Notice(
            NoticeLevel.Warning,
            Texts.LimitedCallTooSoonHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallTooSoonFormat, callerName, timeLeft),
            ShowToUser: true,
            Exception: null));

        return true;
    }

    /// <summary>
    /// Writes <paramref name="rawData"/> to <c>&lt;caller name&gt;.json</c> and returns whether that worked.
    /// </summary>
    private async Task<bool> WriteDataFileAsync(
        string callerName,
        ImportedData<string> rawData,
        CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(rawData);
        var path = Path.Combine(sharedSettings.Value.LimitedCallDataFolder, $"{callerName}.json");

        try
        {
            await textFileWriter.WriteAsync(path, json, cancellationToken);
        }
        catch (IOException exception)
        {
            PinDataWriteFailed(callerName, path, json, exception);

            return false;
        }
        catch (UnauthorizedAccessException exception)
        {
            PinDataWriteFailed(callerName, path, json, exception);

            return false;
        }

        limitedCallRegister.AddLimitedCallWithUnsavedData(callerName);

        return true;
    }

    /// <summary>
    /// Pins a Warning notice that the data file isn't deleted.
    /// </summary>
    private void PinDataDeleteFailed(string callerName, string path, Exception exception) =>
        PinNotice(new Notice(
            NoticeLevel.Warning,
            Texts.LimitedCallDataDeleteFailedHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallDataDeleteFailedFormat, callerName, path),
            ShowToUser: true,
            exception));

    /// <summary>
    /// Returns the caller name and timeout of limited call <paramref name="methodName"/>, else <see langword="null"/>.
    /// </summary>
    private (string CallerName, TimeSpan Timeout)? FindLimitedCallerInformation(string methodName) =>
        FindLimitedCallAttribute(methodName) is { } limitedCallAttribute
            ? (DefineCallerName(methodName), limitedCallAttribute.Timeout)
            : null;

    private void PinDataWriteFailed(string callerName, string path, string json, Exception exception) =>
        PinNotice(new Notice(
            NoticeLevel.Critical,
            Texts.LimitedCallDataWriteFailedHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallDataWriteFailedFormat, callerName, path),
            ShowToUser: true,
            exception)
        {
            Data = json,
        });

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
}
