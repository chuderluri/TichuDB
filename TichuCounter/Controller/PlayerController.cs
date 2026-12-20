using Microsoft.AspNetCore.Mvc;
using TichuCounter.Model.Dto;
using TichuCounter.Service;
using TichuCounter.Util;

namespace TichuCounter.Controller;

[ApiController]
[Produces("application/json")]
[Route(TichuCounterConstant.Player)]
public class PlayerController : ControllerBase
{
    private readonly IPlayerService _playerService;

    public PlayerController(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PlayerWithGroupsDto>> GetById(Guid id)
    {
        return Ok(await _playerService.GetById(id));
    }

    [HttpPost]
    public async Task<ActionResult<PlayerWithGroupsDto>> AddOrUpdate([FromBody] PlayerAddOrUpdateDto dto)
    {
        return Ok(await _playerService.AddOrUpdate(dto));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _playerService.Delete(id);
        return NoContent();
    }
}
