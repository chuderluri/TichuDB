using System.Net.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TichuCounter;
using TichuCounter.Data;

namespace TichuCounterTest.TestUtil;

public class TestingWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName;
    private readonly TimeProvider _timeProvider;

    private TestingWebApplicationFactory(string dbName, TimeProvider timeProvider)
    {
        _dbName = dbName;
        _timeProvider = timeProvider;
    }

    public static TestingWebApplicationFactory CreateInstance(string? dbName = null, TimeProvider? timeProvider = null)
    {
        return new TestingWebApplicationFactory(dbName ?? Guid.NewGuid().ToString(), timeProvider ?? TimeProvider.System);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(c =>
            {
                c.RemoveAll<TichuCounterDbContext>();
                c.RemoveAll<DbContextOptions<TichuCounterDbContext>>();
                c.RemoveAll<TimeProvider>();

                c.AddDbContext<TichuCounterDbContext>(o =>
                    o.UseInMemoryDatabase(_dbName).ConfigureWarnings(cfg => cfg.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                );
                c.AddSingleton(_timeProvider);
            }
        );
    }

    public TichuCounterDbContext GetDbContext()
    {
        var dbContext = Services.GetService(typeof(TichuCounterDbContext)) as TichuCounterDbContext ?? throw new NullReferenceException();
        return dbContext;
    }
}
