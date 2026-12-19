using System.Diagnostics;
using System.Globalization;
using FantasyInformator.App.Resources;
using FantasyInformator.Shared.SessionRecords.Notices;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Diagnostics;

namespace FantasyInformator.App.Components.Errors;

/// <summary>
/// The error page: it shows the data of the notice that broke the application, or of the unhandled exception of a request when there is no notice.
/// </summary>
public partial class Error
{
    /// <summary>
    /// The notice that broke the application, or <see langword="null"/> when the page shows an unhandled exception of a request.
    /// </summary>
    [Parameter]
    public Notice? Notice { get; set; }

    [CascadingParameter]
    private HttpContext? HttpContext { get; set; }

    private string? RequestId { get; set; }

    private DateTime CreatedUtc { get; set; }

    private string? ActionName { get; set; }

    private Exception? Exception { get; set; }

    private string Header => Notice?.Header ?? Texts.ErrorHeader;

    private string Message => Notice?.Message ?? Texts.ErrorMessage;

    private bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    private string CreatedText => CreatedUtc.ToString("u", CultureInfo.InvariantCulture);

    private bool ShowActionName => !string.IsNullOrEmpty(ActionName);

    private bool ShowException => Exception is not null;

    private string? ExceptionText => Exception is null ? null : $"{Exception.GetType().FullName}: {Exception.Message}";

    private bool ShowStackTrace => !string.IsNullOrEmpty(StackTrace);

    private string? StackTrace => Notice?.StackTrace ?? Exception?.StackTrace;

    private bool ShowData => !string.IsNullOrEmpty(Data);

    private string? Data => Notice?.Data;

    protected override void OnParametersSet()
    {
        if (Notice is null)
        {
            RequestId = Activity.Current?.Id ?? HttpContext?.TraceIdentifier;
            CreatedUtc = DateTime.UtcNow;
            ActionName = null;
            Exception = HttpContext?.Features.Get<IExceptionHandlerFeature>()?.Error;
        }
        else
        {
            RequestId = Notice.TraceId?.ToString();
            CreatedUtc = Notice.CreatedUtc;
            ActionName = Notice.ActionName;
            Exception = Notice.Exception;
        }
    }
}
