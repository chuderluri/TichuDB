using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TichuCounter.Model.Dto;

public record GroupAddOrUpdateDto
{
    [JsonRequired]
    public Guid Id { get; init; }

    [Required(AllowEmptyStrings = false)]
    public string Name { get; init; } = "";
}
