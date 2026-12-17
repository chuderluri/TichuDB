using System.Text.Json;
using System.Text.Json.Nodes;
using TichuCounter.Model.Entity;
using TichuCounter.Util;
using TichuCounterTest.TestUtil;

namespace TichuCounterTest.Controller;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class GameODataControllerTest
{
    private const int DbEntriesCount = 3;
    private const string SharedDbName = nameof(GameODataControllerTest);

    [OneTimeSetUp]
    public async Task SeedSharedDb()
    {
        var dbContext = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext();
        await dbContext.AddRangeAsync(
            Enumerable.Range(0, DbEntriesCount).Select(index => TestModelFactory.Create<GameEntity>(x =>
                    {
                        x.Name = $"Name-{index}";
                        x.Rounds = [];
                        x.Group = null;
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
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        Assert.That(responseBody, Is.Not.Null);
        Assert.That(responseBody, Is.EqualTo(DbEntriesCount.ToString()));
    }

    [TestCase("?$count=true", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$top=1&$skip=1", 1, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$filter=name eq 'Name-1'", 1, 1)]
    [TestCase("?$count=true&$select=id,name,created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created&$filter=name eq 'Name-0'&$select=id,name,created", 1, 1)]
    public async Task Get(string query, int count, int totalCount)
    {
        // Arrange
        var httpClient = TestingWebApplicationFactory.CreateInstance(SharedDbName).CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataGame}{query}");

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);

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

    [Test]
    public async Task GetCheckFirst()
    {
        // Arrange
        var httpClient = TestingWebApplicationFactory.CreateInstance(SharedDbName).CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataGame}?$count=true&$orderBy=id");

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);

        var jsonNode = JsonNode.Parse(responseBody);
        Assert.That(jsonNode, Is.Not.Null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode["value"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode["value"]?.AsArray(), Has.Count.EqualTo(DbEntriesCount));
            Assert.That(jsonNode["@odata.count"]?.GetValue<int>(), Is.EqualTo(DbEntriesCount));
            Assert.That(jsonNode["@odata.context"]?.GetValue<string>(), Is.Not.Empty);
        }

        var first = jsonNode["value"]?.AsArray()[0]?.AsObject();
        var firstEntity = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext().Games.OrderBy(g => g.Id).First();
        Assert.That(first, Is.Not.Null);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(first["id"]?.GetValue<string>(), Is.EqualTo(firstEntity.Id.ToString()));
            Assert.That(first["created"]?.GetValue<string>(), Does.Match(TestUtil.TestUtil.ExpectedODataDateTimeFormat));
            Assert.That(first["created"]?.GetValue<DateTimeOffset>(), Is.EqualTo(firstEntity.Created));
            Assert.That(first["createdBy"]?.GetValue<string>(), Is.EqualTo(firstEntity.CreatedBy));
            Assert.That(first["created"]?.GetValue<string>(), Does.Match(TestUtil.TestUtil.ExpectedODataDateTimeFormat));
            Assert.That(first["updated"]?.GetValue<DateTimeOffset>(), Is.EqualTo(firstEntity.Updated));
            Assert.That(first["updatedBy"]?.GetValue<string>(), Is.EqualTo(firstEntity.UpdatedBy));
            Assert.That(first["rowVersion"]?.GetValue<int>(), Is.EqualTo(firstEntity.RowVersion));

            Assert.That(first["name"]?.GetValue<string>(), Is.EqualTo(firstEntity.Name));
            Assert.That(first["pointTarget"]?.GetValue<int>(), Is.EqualTo(firstEntity.PointTarget));
            Assert.That(first["isFinished"]?.GetValue<bool>(), Is.EqualTo(firstEntity.IsFinished));
            Assert.That(first["startedAt"]?.GetValue<string>(), Does.Match(TestUtil.TestUtil.ExpectedODataDateTimeFormat));
            Assert.That(first["startedAt"]?.GetValue<DateTimeOffset>(), Is.EqualTo(firstEntity.StartedAt));
            Assert.That(first["finishedAt"]?.GetValue<string>(), Does.Match(TestUtil.TestUtil.ExpectedODataDateTimeFormat));
            Assert.That(first["finishedAt"]?.GetValue<DateTimeOffset>(), Is.EqualTo(firstEntity.FinishedAt));
            Assert.That(first["groupId"]?.GetValue<string>(), Is.EqualTo(firstEntity.GroupId?.ToString()));
        }
    }
}
