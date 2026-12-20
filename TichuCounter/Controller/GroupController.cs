using Microsoft.AspNetCore.Mvc;
using TichuCounter.Model.Dto;
using TichuCounter.Service;
using TichuCounter.Util;

namespace TichuCounter.Controller;

[ApiController]
[Produces("application/json")]
[Route(TichuCounterConstant.Group)]
public class GroupController : ControllerBase
{
    private readonly IGroupService _groupService;

    public GroupController(IGroupService groupService)
    {
        _groupService = groupService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupWithPlayersDto>> GetById(Guid id)
    {
        return Ok(await _groupService.GetById(id));
    }

    [HttpPost]
    public async Task<ActionResult<GroupWithPlayersDto>> AddOrUpdate([FromBody] GroupAddOrUpdateDto dto)
    {
        return Ok(await _groupService.AddOrUpdate(dto));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _groupService.Delete(id);
        return NoContent();
    }
}
