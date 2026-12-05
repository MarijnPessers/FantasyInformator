namespace FantasyInformator.Shared.SessionRecords.Notices;

/// <summary>
/// A board to pin notices on.
/// </summary>
public interface INoticeBoard
{
    /// <summary>
    /// Puts <paramref name="notice"/> on the board.
    /// </summary>
    void Pin(Notice notice);
}
