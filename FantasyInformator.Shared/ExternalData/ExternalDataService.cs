using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using FantasyInformator.Shared.CustomExceptions;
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
    /// Gets the data of the calling method as the external service gives it, not mapped, with the time of the data.
    /// When the external call gets an answer outside the 200 range, it pins an error and returns no data
    /// (<see langword="default"/>).
    /// </summary>
    /// <typeparam name="TRaw">The data of the external call, as the external service gives it.</typeparam>
    /// <param name="externalCall">Makes the external call and returns its data as the external service gives it.</param>
    /// <param name="methodName">The name of the calling method, which the compiler fills in.</param>
    protected virtual async Task<(TRaw? Data, DateTime Timestamp)?> GetDataAsync<TRaw>(
        Func<CancellationToken, Task<TRaw>> externalCall,
        CancellationToken cancellationToken,
        [CallerMemberName] string methodName = "")
    {
        try
        {
            return (await externalCall(cancellationToken), DateTime.UtcNow);
        }
        catch (HttpRequestException exception) when (exception.StatusCode is { } statusCode)
        {
            noticeBoard.Pin(new Notice(
                NoticeLevel.Error,
                Texts.ExternalCallFailedStatusHeader,
                string.Format(
                    CultureInfo.CurrentCulture,
                    ExternalCallFailedStatusFormat,
                    CreateCallerName(methodName),
                    (int)statusCode,
                    statusCode),
                ShowToUser: true,
                exception));

            return (default, DateTime.UtcNow);
        }
    }

    /// <summary>
    /// Maps the data that <see cref="GetDataAsync{TRaw}"/> returned to models, keeping its time. Returns
    /// <see langword="null"/> when <paramref name="result"/> is <see langword="null"/>. When mapping fails because a
    /// required value is empty or a mapper can't map, it pins an error and returns <see langword="null"/>.
    /// </summary>
    /// <typeparam name="TRaw">The data of the external call, as the external service gives it.</typeparam>
    /// <typeparam name="TModel">The model the data is mapped to.</typeparam>
    /// <param name="result">The data and its time, as <see cref="GetDataAsync{TRaw}"/> returned them.</param>
    /// <param name="map">Maps the data to models.</param>
    /// <param name="methodName">The name of the calling method, which the compiler fills in.</param>
    protected (IReadOnlyList<TModel> Models, DateTime Timestamp)? Map<TRaw, TModel>(
        (TRaw? Data, DateTime Timestamp)? result,
        Func<TRaw?, IReadOnlyList<TModel>> map,
        [CallerMemberName] string methodName = "")
    {
        if (result is not { } rawResult)
        {
            return null;
        }

        try
        {
            return (map(rawResult.Data), rawResult.Timestamp);
        }
        catch (ArgumentException exception)
        {
            PinMappingFailed(methodName, exception);

            return null;
        }
        catch (MappingException exception)
        {
            PinMappingFailed(methodName, exception);

            return null;
        }
    }

    /// <summary>
    /// Pins <paramref name="notice"/> on the notice board of this service, so a derived service doesn't need the notice
    /// board again.
    /// </summary>
    protected void PinNotice(Notice notice) => noticeBoard.Pin(notice);

    /// <summary>
    /// Creates the caller name of a method of this service: the full name of its class, a dot and the method name.
    /// </summary>
    /// <param name="methodName">The name of the method, such as <c>GetPlayersAsync</c>.</param>
    protected string CreateCallerName(string methodName) => $"{GetType().FullName}.{methodName}";

    private void PinMappingFailed(string methodName, Exception exception) =>
        noticeBoard.Pin(new Notice(
            NoticeLevel.Error,
            Texts.ExternalDataMappingFailedHeader,
            string.Format(CultureInfo.CurrentCulture, ExternalDataMappingFailedFormat, CreateCallerName(methodName)),
            ShowToUser: true,
            exception));
}
