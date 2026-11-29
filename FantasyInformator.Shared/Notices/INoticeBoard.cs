namespace FantasyInformator.Shared.Notices;

/// <summary>A board where any project pins notices without knowing who reads them.</summary>
public interface INoticeBoard
{
    /// <summary>Puts <paramref name="notice"/> on the board.</summary>
    void Pin(Notice notice);
}
