using System.Text.Json;
using System.Text.Json.Nodes;
using TichuCounter.Model.Entity;
using TichuCounter.Util;
using TichuCounterTest.TestUtil;

namespace TichuCounterTest.Controller;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class RoundODataControllerTest
{
    private const int DbEntriesCount = 3;
    private const string SharedDbName = nameof(RoundODataControllerTest);

    [OneTimeSetUp]
    public async Task SeedSharedDb()
    {
        var dbContext = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext();
        await dbContext.AddRangeAsync(
            Enumerable.Range(0, DbEntriesCount).Select(index => TestModelFactory.Create<RoundEntity>(x =>
                    {
                        x.PointsTeamA = index * 5;
                        x.TeamASeat1 = null;
                        x.TeamASeat2 = null;
                        x.TeamBSeat1 = null;
                        x.TeamBSeat2 = null;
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
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataRound}/$count");

        // Assert
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.That(responseBody, Is.Not.Null);
        Assert.That(responseBody, Is.EqualTo(DbEntriesCount.ToString()));
    }

    [TestCase("?$count=true", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$top=1&$skip=1", 1, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$filter=pointsTeamA eq 10", 1, 1)]
    [TestCase("?$count=true&$select=id,pointsTeamA,created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created&$filter=pointsTeamA eq 10&$select=id,pointsTeamA,created", 1, 1)]
    public async Task Get(string query, int count, int totalCount)
    {
        // Arrange
        var httpClient = TestingWebApplicationFactory.CreateInstance(SharedDbName).CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataRound}{query}");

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

    [Test]
    public async Task Get()
    {
        // Arrange
        var httpClient = TestingWebApplicationFactory.CreateInstance(SharedDbName).CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataRound}?$count=true&$orderBy=id");

        // Assert
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();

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
        var firstEntity = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext().Rounds.OrderBy(g => g.Id).First();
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

            // Assert.That(first["name"]?.GetValue<string>(), Is.EqualTo(firstEntity.Name));
            // Assert.That(first["pointTarget"]?.GetValue<int>(), Is.EqualTo(firstEntity.PointTarget));
            // Assert.That(first["isFinished"]?.GetValue<bool>(), Is.EqualTo(firstEntity.IsFinished));
            // Assert.That(first["startedAt"]?.GetValue<string>(), Does.Match(TestUtil.TestUtil.ExpectedODataDateTimeFormat));
            // Assert.That(first["startedAt"]?.GetValue<DateTimeOffset>(), Is.EqualTo(firstEntity.StartedAt));
            // Assert.That(first["finishedAt"]?.GetValue<string>(), Does.Match(TestUtil.TestUtil.ExpectedODataDateTimeFormat));
            // Assert.That(first["finishedAt"]?.GetValue<DateTimeOffset>(), Is.EqualTo(firstEntity.FinishedAt));
        }
    }
}
