using Microsoft.EntityFrameworkCore;
using TichuCounter.Data;
using TichuCounter.Util;

namespace TichuCounterTest.TestUtil;

public static class InMemoryDbContext
{
    public static TichuCounterDbContext Create(string? databaseName = null, TimeProvider? timeProvider = null)
    {
        var options = new DbContextOptionsBuilder<TichuCounterDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        var auditNameProvider = new Mock<IAuditNameProvider>();
        auditNameProvider.Setup(p => p.GetAuditName()).Returns("Unknown");

        var dbContext = new TichuCounterDbContext(options, auditNameProvider.Object, timeProvider ?? TimeProvider.System);
        dbContext.Database.EnsureCreated();

        return dbContext;
    }
}
