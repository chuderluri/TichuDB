using TichuCounter.Model.Dto;

namespace TichuCounter.Service;

public interface IPlayerService
{
    Task<PlayerWithGroupsDto> GetById(Guid id);
    Task<PlayerDto> AddOrUpdate(PlayerAddOrUpdateDto dto);
    Task Delete(Guid id);
}
