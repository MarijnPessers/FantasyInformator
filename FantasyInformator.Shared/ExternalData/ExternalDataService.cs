using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using FantasyInformator.Shared.CustomExceptions;
using FantasyInformator.Shared.Extensions;
using FantasyInformator.Shared.ExternalCalls;
using FantasyInformator.Shared.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;

namespace FantasyInformator.Shared.ExternalData;

/// <summary>
/// The base of a service that gets data from an external service, so every get returns its data with a timestamp.
/// </summary>
public abstract class ExternalDataService(INoticeBoard noticeBoard)
{
    private static readonly CompositeFormat ExternalCallFailedStatusFormat =
        CompositeFormat.Parse(Texts.ExternalCallFailedStatusMessage);

    private static readonly CompositeFormat ExternalDataMappingFailedFormat =
        CompositeFormat.Parse(Texts.ExternalDataMappingFailedMessage);

    /// <summary>
    /// Returns the mapped answer of <paramref name="externalCall"/> as imported data, else <see langword="null"/>.
    /// </summary>
    /// <param name="leagueInstanceExternalId">Empty when the league id isn't part of the call.</param>
    /// <param name="methodName">The name of the calling method, which the compiler fills in.</param>
    protected virtual async Task<ImportedData<TModel>?> GetDataAsync<TExternalModel, TModel>(
        Func<CancellationToken, Task<string>> externalCall,
        Func<string, IReadOnlyList<TExternalModel>> convertRawData,
        Func<IReadOnlyList<TExternalModel>, IReadOnlyList<TModel>> mapExternalModels,
        string leagueInstanceExternalId,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
    {
        var callerName = DefineCallerName(methodName);
        var rawData = await GetRawDataAsync(externalCall, callerName, cancellationToken);

        return rawData is not null && ConvertRawData(rawData, convertRawData, callerName) is { } importedData
            ? MapImportedData(importedData, mapExternalModels, callerName, leagueInstanceExternalId)
            : null;
    }

    /// <summary>
    /// Returns the answer text of <paramref name="externalCall"/> as <see cref="ImportedData{T}"/>; none on non-200,
    /// <see langword="null"/> on a timeout or cancel.
    /// </summary>
    protected Task<ImportedData<string>?> GetRawDataAsync(
        Func<CancellationToken, Task<string>> externalCall,
        string callerName,
        CancellationToken cancellationToken)
    {
        return ExternalCallHandler.GetAsync(GetAnswerAsync, callerName, noticeBoard, cancellationToken);

        async Task<ImportedData<string>> GetAnswerAsync(CancellationToken token)
        {
            try
            {
                return new([await externalCall(token)], DateTime.UtcNow, CallerName: null);
            }
            catch (HttpRequestException exception) when (exception.StatusCode is { } statusCode)
            {
                noticeBoard.Pin(new Notice(
                    NoticeLevel.Error,
                    Texts.ExternalCallFailedStatusHeader,
                    string.Format(
                        CultureInfo.CurrentCulture,
                        ExternalCallFailedStatusFormat,
                        callerName,
                        (int)statusCode,
                        statusCode),
                    ShowToUser: true,
                    exception));

                return new([], DateTime.UtcNow, CallerName: null);
            }
        }
    }

    /// <summary>
    /// Converts the answer text in <paramref name="rawData"/> to external models, else <see langword="null"/>.
    /// </summary>
    protected ImportedData<TExternalModel>? ConvertRawData<TExternalModel>(
        ImportedData<string> rawData,
        Func<string, IReadOnlyList<TExternalModel>> convertRawData,
        string callerName)
    {
        try
        {
            return new([.. rawData.Data.SelectMany(convertRawData)], rawData.Timestamp, CallerName: null);
        }
        catch (JsonException exception)
        {
            PinMappingFailed(callerName, exception);

            return null;
        }
    }

    /// <summary>
    /// Maps the imported data to models with their caller name and league instance, or returns null when that fails.
    /// </summary>
    protected ImportedData<TModel>? MapImportedData<TExternalModel, TModel>(
        ImportedData<TExternalModel> importedData,
        Func<IReadOnlyList<TExternalModel>, IReadOnlyList<TModel>> mapExternalModels,
        string callerName,
        string leagueInstanceExternalId)
    {
        try
        {
            return new(mapExternalModels(importedData.Data), importedData.Timestamp, callerName)
            {
                LeagueInstanceExternalId = leagueInstanceExternalId,
            };
        }
        catch (ArgumentException exception)
        {
            PinMappingFailed(callerName, exception);

            return null;
        }
        catch (MappingException exception)
        {
            PinMappingFailed(callerName, exception);

            return null;
        }
    }

    /// <summary>
    /// Pins <paramref name="notice"/> on the notice board of this service, so a derived service doesn't need the notice
    /// board again.
    /// </summary>
    protected void PinNotice(Notice notice) => noticeBoard.Pin(notice);

    /// <summary>
    /// Creates the caller name of a method of this service with <see cref="TypeExtensions.CreateCallerName"/>.
    /// </summary>
    /// <param name="methodName">The name of the method, such as <c>GetPlayersAsync</c>.</param>
    protected string DefineCallerName(string methodName) => GetType().CreateCallerName(methodName);

    private void PinMappingFailed(string callerName, Exception exception) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Error,
            Texts.ExternalDataMappingFailedHeader,
            string.Format(CultureInfo.CurrentCulture, ExternalDataMappingFailedFormat, callerName),
            ShowToUser: true,
            exception));
}
