using System.Collections.Immutable;

namespace TichuCounter.Model.Dto;

public record PlayerWithGroupsDto : PlayerDto
{
    public ImmutableArray<GroupDto> Groups { get; init; }
}
