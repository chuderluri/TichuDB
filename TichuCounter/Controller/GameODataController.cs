using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using TichuCounter.Data;
using TichuCounter.Util;

namespace TichuCounter.Controller;

[Route(TichuCounterConstant.ODataGame)]
public class GameODataController : ODataController
{
    private readonly TichuCounterDbContext _dbContext;

    public GameODataController(TichuCounterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [EnableQuery(PageSize = 100)]
    [HttpGet("")]
    [HttpGet("$count")]
    public IActionResult Get()
    {
        return Ok(_dbContext.Games);
    }
}
