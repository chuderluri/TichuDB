using TichuCounter.Model.Dto;

namespace TichuCounter.Service;

public interface IGroupService
{
    Task<GroupWithPlayersDto> GetById(Guid id);
    Task<GroupWithPlayersDto> AddOrUpdate(GroupAddOrUpdateDto dto);
    Task Delete(Guid id);
}
