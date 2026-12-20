using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using AutoFixture;
using TichuCounter.Model.Entity;
using TichuCounter.Util;
using TichuCounterTest.TestUtil;
using static TichuCounterTest.TestUtil.TestUtil;

namespace TichuCounterTest.Controller;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class PlayerControllerTest
{
    #region GetById

    [Test]
    public async Task GetById_ReturnsPlayer_WhenItExists()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var player = TestModelFactory.AutoFixture.Build<PlayerEntity>()
            .With(p => p.PlayerInGroups, [])
            .Create();
        await factory.GetDbContext().Players.AddAsync(player);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.Player}/{player.Id}");

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["id"]?.GetValue<Guid>(), Is.EqualTo(player.Id));
            Assert.That(jsonNode?["created"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["created"]?.GetValue<DateTimeOffset>(), Is.EqualTo(player.Created));
            Assert.That(jsonNode?["createdBy"]?.GetValue<string>(), Is.EqualTo(player.CreatedBy));
            Assert.That(jsonNode?["updated"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["updated"]?.GetValue<DateTimeOffset>(), Is.EqualTo(player.Updated));
            Assert.That(jsonNode?["updatedBy"]?.GetValue<string>(), Is.EqualTo(player.UpdatedBy));
            Assert.That(jsonNode?["rowVersion"]?.GetValue<int>(), Is.EqualTo(player.RowVersion));
            Assert.That(jsonNode?["name"]?.GetValue<string>(), Is.EqualTo(player.Name));
            Assert.That(jsonNode?["groups"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode?["groups"]?.AsArray(), Has.Count.EqualTo(3));
            Assert.That(jsonNode?["groups"]?[0]?["id"]?.GetValue<Guid>(), Is.EqualTo(player.Groups[0].Id));
            Assert.That(jsonNode?["groups"]?[0]?["name"]?.GetValue<string>(), Is.EqualTo(player.Groups[0].Name));
            Assert.That(jsonNode?["groups"]?[1]?["id"]?.GetValue<Guid>(), Is.EqualTo(player.Groups[1].Id));
            Assert.That(jsonNode?["groups"]?[1]?["name"]?.GetValue<string>(), Is.EqualTo(player.Groups[1].Name));
            Assert.That(jsonNode?["groups"]?[2]?["id"]?.GetValue<Guid>(), Is.EqualTo(player.Groups[2].Id));
            Assert.That(jsonNode?["groups"]?[2]?["name"]?.GetValue<string>(), Is.EqualTo(player.Groups[2].Name));
        }
    }

    [Test]
    public async Task GetById_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();
        var id = Guid.NewGuid();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.Player}/{id}");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        var responseBody = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["title"]?.GetValue<string>(), Is.EqualTo("Not Found"), responseBody);
            Assert.That(jsonNode?["status"]?.GetValue<int>(), Is.EqualTo(404), responseBody);
            Assert.That(jsonNode?["detail"]?.GetValue<string>(), Is.EqualTo($"No Player found for Id '{id}'"), responseBody);
            Assert.That(jsonNode?["customErrorCode"]?.GetValue<string>(), Is.EqualTo($"NOT_FOUND"), responseBody);
        }
    }

    #endregion

    #region AddOrUpdate

    [Test]
    public async Task AddOrUpdate_CreatesPlayer_WhenItDoesNotExist()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();
        var id = Guid.NewGuid();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Player,
            CreateJsonContent($$"""{"id":"{{id}}","name":"New Player"}""")
        );

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["id"]?.GetValue<Guid>(), Is.EqualTo(id));
            Assert.That(jsonNode?["name"]?.GetValue<string>(), Is.EqualTo("New Player"));
            Assert.That(jsonNode?["created"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["created"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["createdBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["updated"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["updated"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["updatedBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["rowVersion"]?.GetValue<int>(), Is.Not.Null);
            Assert.That(jsonNode?["groups"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode?["groups"]?.AsArray(), Is.Empty);
            Assert.That(await factory.GetDbContext().Players.FindAsync(id), Is.Not.Null);
        }
    }

    [Test]
    public async Task AddOrUpdate_UpdatesPlayer_WhenItExists()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Group" };
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Old Name", Groups = [group] };
        await factory.GetDbContext().Players.AddAsync(player);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Player,
            CreateJsonContent($$"""{"id":"{{player.Id}}","name":"Updated Name"}""")
        );

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["id"]?.GetValue<Guid>(), Is.EqualTo(player.Id));
            Assert.That(jsonNode?["name"]?.GetValue<string>(), Is.EqualTo("Updated Name"));
            Assert.That(jsonNode?["created"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["created"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["createdBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["updated"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["updated"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["updatedBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["rowVersion"]?.GetValue<int>(), Is.Not.Null);
            Assert.That(jsonNode?["groups"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode?["groups"]?.AsArray(), Has.Count.EqualTo(1));
            Assert.That(jsonNode?["groups"]?[0]?["id"]?.GetValue<Guid>(), Is.EqualTo(player.Groups[0].Id));
            Assert.That(jsonNode?["groups"]?[0]?["name"]?.GetValue<string>(), Is.EqualTo(player.Groups[0].Name));
        }

        var dbContext = factory.GetDbContext();
        dbContext.ChangeTracker.Clear();
        Assert.That((await dbContext.Players.FindAsync(player.Id))?.Name, Is.EqualTo("Updated Name"));
    }

    [Test]
    public async Task AddOrUpdate_ReturnsBadRequest_WhenCreatingPlayerWithEmptyName()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();
        var id = Guid.NewGuid();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Player,
            CreateJsonContent($$"""{"id":"{{id}}","name":""}""")
        );

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await factory.GetDbContext().Players.FindAsync(id), Is.Null);
        }
    }

    [Test]
    public async Task AddOrUpdate_ReturnsBadRequest_WhenUpdatingPlayerWithEmptyName()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Existing Name" };
        await factory.GetDbContext().Players.AddAsync(player);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Player,
            CreateJsonContent($$"""{"id":"{{player.Id}}","name":""}""")
        );

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        var dbContext = factory.GetDbContext();
        dbContext.ChangeTracker.Clear();
        Assert.That((await dbContext.Players.FindAsync(player.Id))?.Name, Is.EqualTo("Existing Name"));
    }

    #endregion

    #region Delete

    [Test]
    public async Task Delete_ReturnsNoContent_AndIsIdempotent()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Player" };
        await factory.GetDbContext().Players.AddAsync(player);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var firstResponse = await httpClient.DeleteAsync($"{TichuCounterConstant.Player}/{player.Id}");
        var secondResponse = await httpClient.DeleteAsync($"{TichuCounterConstant.Player}/{player.Id}");

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        }

        var dbContext = factory.GetDbContext();
        dbContext.ChangeTracker.Clear();
        Assert.That(await dbContext.Players.FindAsync(player.Id), Is.Null);
    }

    [Test]
    public async Task Delete_ReturnsNoContent_WhenPlayerDoesNotExist()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.DeleteAsync($"{TichuCounterConstant.Player}/{Guid.NewGuid()}");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
    }

    #endregion
}
