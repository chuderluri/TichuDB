using Microsoft.EntityFrameworkCore;
using TichuCounter.Data;
using TichuCounter.Model;
using TichuCounter.Model.Dto;
using TichuCounter.Model.Mapper;

namespace TichuCounter.Service;

public class PlayerService : IPlayerService
{
    private readonly TichuCounterDbContext _dbContext;

    public PlayerService(TichuCounterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PlayerWithGroupsDto> GetById(Guid id)
    {
        var player = await _dbContext.Players.Include(p => p.Groups).FirstOrDefaultAsync(p => p.Id == id) ??
                     throw ErrorResponseException.NotFound(id, "Player");
        return ObjectMapper.ToPlayerWithGroupsDto(player);
    }

    public async Task<PlayerDto> AddOrUpdate(PlayerAddOrUpdateDto dto)
    {
        var player = await _dbContext.Players.FindAsync(dto.Id);
        if (player is null)
        {
            player = ObjectMapper.ToPlayerEntity(dto);
            await _dbContext.Players.AddAsync(player);
        }
        else
        {
            player.Name = dto.Name;
        }

        await _dbContext.SaveChangesAsync();
        return ObjectMapper.ToPlayerDto(player);
    }

    public async Task Delete(Guid id)
    {
        var player = await _dbContext.Players.FindAsync(id);
        if (player is null)
        {
            return;
        }

        _dbContext.Players.Remove(player);
        await _dbContext.SaveChangesAsync();
    }
}
