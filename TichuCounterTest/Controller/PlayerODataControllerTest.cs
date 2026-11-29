using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using TichuCounter.Model.Entity;
using TichuCounter.Util;
using TichuCounterTest.TestUtil;

// ReSharper disable EntityFramework.NPlusOne.IncompleteDataUsage

namespace TichuCounterTest.Controller;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class PlayerODataControllerTest
{
    private const int DbEntriesCount = 3;
    private const string SharedDbName = nameof(PlayerODataControllerTest);

    [OneTimeSetUp]
    public async Task SeedSharedDb()
    {
        var dbContext = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext();
        var groups = Enumerable.Range(0, 2).Select(i => TestModelFactory.Create<GroupEntity>(x =>
                {
                    x.Name = $"Group-{i}";
                    x.PlayerInGroups = [];
                    x.Players = [];
                }
            )
        ).ToList();
        await dbContext.AddRangeAsync(groups);
        var players = Enumerable.Range(0, DbEntriesCount).Select(index => TestModelFactory.Create<PlayerEntity>(x =>
                {
                    x.Name = $"Name-{index}";
                    x.PlayerInGroups = [];
                    x.Groups = [];
                }
            )
        ).ToList();
        await dbContext.AddRangeAsync(players);
        foreach (var group in groups)
        {
            foreach (var player in players)
            {
                await dbContext.AddAsync(
                    TestModelFactory.Create<PlayerInGroupEntity>(x =>
                        {
                            x.PlayerId = player.Id;
                            x.Player = player;
                            x.GroupId = group.Id;
                            x.Group = group;
                        }
                    )
                );
            }
        }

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
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataPlayer}/$count");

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
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataPlayer}{query}");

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
        var response = await httpClient.GetAsync($"{TichuCounterConstant.ODataPlayer}?$count=true&$orderBy=id&$expand=groups($orderby=name)");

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
        var firstEntity = TestingWebApplicationFactory.CreateInstance(SharedDbName).GetDbContext().Players.Include(p => p.Groups!.OrderBy(g => g.Name))
            .OrderBy(g => g.Id).First();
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
            Assert.That(first["groups"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
        }

        var odataGroups = first["groups"]?.AsArray();

        Assert.That(odataGroups, Is.Not.Null.And.Count.EqualTo(2));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(odataGroups[0]?["id"]?.GetValue<string>(), Is.EqualTo(firstEntity.Groups![0].Id.ToString()));
            Assert.That(odataGroups[0]?["name"]?.GetValue<string>(), Is.EqualTo(firstEntity.Groups![0].Name));
        }
    }
}
