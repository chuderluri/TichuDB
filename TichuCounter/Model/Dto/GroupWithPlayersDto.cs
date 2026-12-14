using System.Collections.Immutable;

namespace TichuCounter.Model.Dto;

public record GroupWithPlayersDto : GroupDto
{
    public ImmutableArray<PlayerDto> Players { get; init; }
}
