using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Routing;
using TichuCounter.Model.Entity;
using TichuCounter.Util;
using TichuCounterTest.TestUtil;

namespace TichuCounterTest.Controller;

public class GameODataControllerTest
{
    private const int DbEntriesCount = 3;
    private const string SharedDbName = nameof(GameODataControllerTest);

    [OneTimeSetUp]
    public async Task SeedSharedDb()
    {
        var dbContext = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext();
        await dbContext.AddRangeAsync(
            Enumerable.Range(0, DbEntriesCount).Select(index => TestModelFactory.CreateEntity<GameEntity>(x =>
                    {
                        x.Name = $"Name-{index}";
                        x.Rounds = [];
                    }
                )
            )
        );
        await dbContext.SaveChangesAsync();
    }

    [OneTimeTearDown]
    public async Task DestroySharedDb()
    {
        var dbContext = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext();
        await dbContext.Database.EnsureDeletedAsync();
    }

    [Test]
    public async Task GetCount()
    {
        // Arrange
        var httpClient = TestingWebApplicationFactory.CreateInstance(SharedDbName).CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataGame}/$count");

        // Assert
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.That(responseBody, Is.Not.Null);
        Assert.That(responseBody, Is.EqualTo(DbEntriesCount.ToString()));
    }

    [TestCase("?$count=true", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$top=1&$skip=1", 1, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$filter=text eq 'Text-1'", 1, 1)]
    [TestCase("?$count=true&$select=id,text,created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created&$filter=text eq 'Text-0'&$select=id,text,created", 1, 1)]
    public async Task Get(string query, int count, int totalCount)
    {
        // Arrange
        var httpClient = TestingWebApplicationFactory.CreateInstance(SharedDbName).CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataGame}{query}");

        // Assert
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();

        var jsonNode = JsonNode.Parse(responseBody);
        Assert.That(jsonNode, Is.Not.Null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode["value"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode["value"]?.AsArray(), Has.Count.EqualTo(count));
            Assert.That(jsonNode["@odata.count"]?.GetValue<int>(), Is.EqualTo(totalCount));
            Assert.That(jsonNode["@odata.context"]?.GetValue<string>(), Is.Not.Empty);
        }
    }
}
