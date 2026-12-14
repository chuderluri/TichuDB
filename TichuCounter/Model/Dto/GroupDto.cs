using System.Collections.Immutable;

namespace TichuCounter.Model.Dto;

public record GroupDto : GroupAddOrUpdateDto
{
    public DateTimeOffset Created { get; init; }
    public string CreatedBy { get; init; } = "";
    public DateTimeOffset Updated { get; init; }
    public string UpdatedBy { get; init; } = "";
    public int RowVersion { get; init; }
}
