using FantasyInformator.Shared.Attributes;

namespace FantasyInformator.Database.Models;

internal abstract class BaseEntityDb
{
    public Guid Id { get; set; }

    [CompareOnImport(false)]
    public DateTime CreatedUtc { get; set; }

    [CompareOnImport(false)]
    public DateTime UpdatedUtc { get; set; }
}
