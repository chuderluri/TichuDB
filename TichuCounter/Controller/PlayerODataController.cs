using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using TichuCounter.Data;
using TichuCounter.Util;

namespace TichuCounter.Controller;

[Route(TichuCounterConstant.ODataPlayer)]
public class PlayerODataController : ODataController
{
    private readonly TichuCounterDbContext _dbContext;

    public PlayerODataController(TichuCounterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [EnableQuery(PageSize = 100)]
    [HttpGet("")]
    [HttpGet("$count")]
    public IActionResult Get()
    {
        return Ok(_dbContext.Players);
    }
}
