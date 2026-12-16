using TichuCounter.Model.Dto;

namespace TichuCounter.Service;

public interface IPlayerService
{
    Task<PlayerDto> GetById(Guid id);
    Task<PlayerDto> AddOrUpdate(PlayerAddOrUpdateDto dto);
}
