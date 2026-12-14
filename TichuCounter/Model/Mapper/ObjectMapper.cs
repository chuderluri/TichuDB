using Riok.Mapperly.Abstractions;
using TichuCounter.Model.Dto;
using TichuCounter.Model.Entity;

namespace TichuCounter.Model.Mapper;

[Mapper]
public static partial class ObjectMapper
{
    #region Group

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public static partial GroupDto ToGroupDto(GroupEntity entity);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public static partial GroupWithPlayersDto ToGroupWithPlayersDto(GroupEntity entity);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public static partial GroupEntity ToGroupEntity(GroupAddOrUpdateDto dto);

    #endregion

    #region Player

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public static partial PlayerDto ToPlayerDto(PlayerEntity entity);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public static partial PlayerWithGroupsDto ToPlayerWithGroupsDto(PlayerEntity entity);

    [MapperRequiredMapping(RequiredMappingStrategy.Source)]
    public static partial PlayerEntity ToPlayerEntity(PlayerAddOrUpdateDto dto);

    #endregion
}
