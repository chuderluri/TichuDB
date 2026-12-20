using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using TichuCounter.Data;
using TichuCounter.Model;
using TichuCounter.Model.Dto;
using TichuCounter.Model.Entity;
using TichuCounter.Model.Mapper;

namespace TichuCounter.Service;

public class GroupService : IGroupService
{
    private readonly TichuCounterDbContext _dbContext;
    private readonly IIncludableQueryable<GroupEntity, List<PlayerEntity>?> _groups;

    public GroupService(TichuCounterDbContext dbContext)
    {
        _dbContext = dbContext;
        _groups = _dbContext.Groups.Include(g => g.Players);
    }

    public async Task<GroupWithPlayersDto> GetById(Guid id)
    {
        var group = await _groups.FirstOrDefaultAsync(g => g.Id == id) ?? throw ErrorResponseException.NotFound(id, "Group");
        return ObjectMapper.ToGroupWithPlayersDto(group);
    }

    public async Task<GroupWithPlayersDto> AddOrUpdate(GroupAddOrUpdateDto dto)
    {
        var group = await _groups.FirstOrDefaultAsync(g => g.Id == dto.Id);
        if (group is null)
        {
            group = ObjectMapper.ToGroupEntity(dto);
            await _dbContext.Groups.AddAsync(group);
        }
        else
        {
            group.Name = dto.Name;
        }

        await _dbContext.SaveChangesAsync();
        return ObjectMapper.ToGroupWithPlayersDto(group);
    }

    public async Task Delete(Guid id)
    {
        var group = await _dbContext.Groups.FindAsync(id);
        if (group is null)
        {
            return;
        }

        _dbContext.Groups.Remove(group);
        await _dbContext.SaveChangesAsync();
    }
}
