using System.Text.Json;
using System.Text.Json.Nodes;
using TichuCounter.Model;
using TichuCounter.Model.Entity;
using TichuCounter.Util;
using TichuCounterTest.TestUtil;

namespace TichuCounterTest.Controller;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class SeatODataControllerTest
{
    private const int DbEntriesCount = 3;
    private const string SharedDbName = nameof(SeatODataControllerTest);

    [OneTimeSetUp]
    public async Task SeedSharedDb()
    {
        var dbContext = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext();
        await dbContext.AddRangeAsync(
            Enumerable.Range(0, DbEntriesCount).Select(index => TestModelFactory.Create<SeatEntity>(x =>
                    {
                        x.TichuResult = (ETichuResult) (index % Enum.GetValues<ETichuResult>().Length);
                        x.Player = null;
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
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataSeat}/$count");

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        Assert.That(responseBody, Is.Not.Null);
        Assert.That(responseBody, Is.EqualTo(DbEntriesCount.ToString()));
    }

    [TestCase("?$count=true", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$top=1&$skip=1", 1, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$filter=tichuResult eq 'None'", 1, 1)]
    [TestCase("?$count=true&$select=id,tichuResult,created", DbEntriesCount, DbEntriesCount)]
    [TestCase("?$count=true&$orderby=created&$filter=tichuResult eq 'TichuFailed'&$select=id,tichuResult,created", 1, 1)]
    public async Task Get(string query, int count, int totalCount)
    {
        // Arrange
        var httpClient = TestingWebApplicationFactory.CreateInstance(SharedDbName).CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataSeat}{query}");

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
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataSeat}?$count=true&$orderBy=id");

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
        var firstEntity = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext().Seats.OrderBy(g => g.Id).First();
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

            Assert.That(first["tichuResult"]?.GetValue<string>(), Is.EqualTo(firstEntity.TichuResult.ToString()));
            Assert.That(first["playerId"]?.GetValue<Guid>(), Is.EqualTo(firstEntity.PlayerId));
        }
    }
}
