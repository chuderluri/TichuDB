namespace TichuCounter.Model.Dto;

public record PlayerDto : PlayerAddOrUpdateDto
{
    public DateTimeOffset Created { get; init; }
    public string CreatedBy { get; init; } = "";
    public DateTimeOffset Updated { get; init; }
    public string UpdatedBy { get; init; } = "";
    public int RowVersion { get; init; }
}
