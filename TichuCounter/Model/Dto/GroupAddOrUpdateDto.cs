using System.Text.Json.Serialization;

namespace TichuCounter.Model.Dto;

public record GroupAddOrUpdateDto
{
    [JsonRequired]
    public Guid Id { get; init; }

    public string Name { get; init; } = "";
}
