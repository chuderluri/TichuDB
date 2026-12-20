using TichuCounter.Model.Dto;

namespace TichuCounter.Service;

public interface IPlayerService
{
    Task<PlayerWithGroupsDto> GetById(Guid id);
    Task<PlayerWithGroupsDto> AddOrUpdate(PlayerAddOrUpdateDto dto);
    Task Delete(Guid id);
}
