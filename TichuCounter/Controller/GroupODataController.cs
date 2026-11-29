using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using TichuCounter.Data;
using TichuCounter.Util;

namespace TichuCounter.Controller;

[Route(TichuCounterConstant.ODataGroup)]
public class GroupODataController : ODataController
{
    private readonly TichuCounterDbContext _dbContext;

    public GroupODataController(TichuCounterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [EnableQuery(PageSize = 100)]
    [HttpGet("")]
    [HttpGet("$count")]
    public IActionResult Get()
    {
        return Ok(_dbContext.Groups);
    }
}
