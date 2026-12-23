using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using FantasyInformator.Shared.Attributes;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.LimitedCalls;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that has limited calls, which may only be made once per timespan.
/// </summary>
public abstract class LimitedCallService(
    ILimitedCallRegister limitedCallRegister,
    ILimitedCallDataFile limitedCallDataFile,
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

    private static readonly CompositeFormat LimitedCallDataMissingFormat =
        CompositeFormat.Parse(Texts.LimitedCallDataMissingMessage);

    private static readonly CompositeFormat LimitedCallDataUnsavedFormat =
        CompositeFormat.Parse(Texts.LimitedCallDataUnsavedMessage);

    private static readonly CompositeFormat LimitedCallDataReadFailedFormat =
        CompositeFormat.Parse(Texts.LimitedCallDataReadFailedMessage);

    // Throws when a field of ImportedData is missing from the data file, or null when it can't be.
    private static readonly JsonSerializerOptions DataFileSerializerOptions = new()
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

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
        if (FindRequiredLimitedCallerInformation(methodName) is not { } limitedCallerInformation)
        {
            return null;
        }

        var callerName = limitedCallerInformation.CallerName;
        var hasDataFile = HasDataFile(callerName);

        if (!hasDataFile && IsCalledTooSoon(limitedCallerInformation))
        {
            return null;
        }

        var rawData = hasDataFile
            ? await ReadDataFileAsync(callerName, cancellationToken)
            : await GetRawDataAsync(externalCall, callerName, cancellationToken);

        if (rawData is null
            || (!hasDataFile && !await WriteDataFileAsync(callerName, rawData, cancellationToken)))
        {
            return null;
        }

        var importedData = ConvertRawData(rawData, convertRawData, callerName);

        return importedData is not null
            ? MapImportedData(importedData, mapExternalModels, callerName, limitedCallerName: callerName)
            : null;
    }

    /// <summary>
    /// Deletes the data file of a limited call and returns whether it's gone, with a Warning notice pinned when it
    /// didn't exist or can't be deleted.
    /// </summary>
    private bool DeleteDataFile(string callerName)
    {
        var path = limitedCallDataFile.GetPath(callerName);

        if (!HasDataFile(callerName))
        {
            PinDataFileMissing(callerName, path);

            return true;
        }

        try
        {
            limitedCallDataFile.Delete(callerName);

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
    /// Returns whether the limited call has a data file.
    /// </summary>
    private bool HasDataFile(string callerName) => limitedCallDataFile.Exists(callerName);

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
    /// Returns the raw data in the data file with a Warning notice pinned, or null with an Error notice pinned.
    /// </summary>
    private async Task<ImportedData<string>?> ReadDataFileAsync(string callerName, CancellationToken cancellationToken)
    {
        string? json = null;

        try
        {
            json = await limitedCallDataFile.ReadAsync(callerName, cancellationToken);

            if (JsonSerializer.Deserialize<ImportedData<string>>(json, DataFileSerializerOptions) is { } rawData)
            {
                PinUnsavedDataFound(callerName, rawData.Timestamp);

                return rawData;
            }

            PinDataReadFailed(callerName, json, exception: null);
        }
        catch (JsonException exception)
        {
            PinDataReadFailed(callerName, json, exception);
        }
        catch (IOException exception)
        {
            PinDataReadFailed(callerName, json, exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            PinDataReadFailed(callerName, json, exception);
        }

        return null;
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
        var path = limitedCallDataFile.GetPath(callerName);

        try
        {
            await limitedCallDataFile.WriteAsync(callerName, json, cancellationToken);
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

        limitedCallRegister.AddLimitedCallWithUnsavedData(callerName, rawData.Timestamp);

        return true;
    }

    /// <summary>
    /// Pins a Warning notice that the data file to delete doesn't exist.
    /// </summary>
    private void PinDataFileMissing(string callerName, string path) =>
        PinNotice(new Notice(
            NoticeLevel.Warning,
            Texts.LimitedCallDataMissingHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallDataMissingFormat, callerName, path),
            ShowToUser: true,
            Exception: null));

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

    /// <summary>
    /// Pins a Warning notice that unsaved data is going to be saved, with its age.
    /// </summary>
    private void PinUnsavedDataFound(string callerName, DateTime timestamp)
    {
        var age = TimeSpan.FromSeconds(Math.Floor((DateTime.UtcNow - timestamp).TotalSeconds));

        PinNotice(new Notice(
            NoticeLevel.Warning,
            Texts.LimitedCallDataUnsavedHeader,
            string.Format(CultureInfo.CurrentCulture, LimitedCallDataUnsavedFormat, callerName, age),
            ShowToUser: true,
            Exception: null));
    }

    /// <summary>
    /// Pins an Error notice that the data file can't be read, with the text of the file when there is one.
    /// </summary>
    private void PinDataReadFailed(string callerName, string? json, Exception? exception) =>
        PinNotice(new Notice(
            NoticeLevel.Error,
            Texts.LimitedCallDataReadFailedHeader,
            string.Format(
                CultureInfo.CurrentCulture,
                LimitedCallDataReadFailedFormat,
                callerName,
                limitedCallDataFile.GetPath(callerName)),
            ShowToUser: true,
            exception)
        {
            Data = json,
        });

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
