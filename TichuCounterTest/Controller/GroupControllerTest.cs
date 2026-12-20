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
public class GroupControllerTest
{
    #region GetById

    [Test]
    public async Task GetById_ReturnsGroupWithPlayers_WhenItExists()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();

        var group = TestModelFactory.AutoFixture.Build<GroupEntity>()
            .With(p => p.PlayerInGroups, [])
            .Create();
        await factory.GetDbContext().Groups.AddAsync(group);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.Group}/{group.Id}");

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["id"]?.GetValue<Guid>(), Is.EqualTo(group.Id));
            Assert.That(jsonNode?["name"]?.GetValue<string>(), Is.EqualTo(group.Name));
            Assert.That(jsonNode?["created"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["created"]?.GetValue<DateTimeOffset>(), Is.EqualTo(group.Created));
            Assert.That(jsonNode?["createdBy"]?.GetValue<string>(), Is.EqualTo(group.CreatedBy));
            Assert.That(jsonNode?["updated"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["updated"]?.GetValue<DateTimeOffset>(), Is.EqualTo(group.Updated));
            Assert.That(jsonNode?["updatedBy"]?.GetValue<string>(), Is.EqualTo(group.UpdatedBy));
            Assert.That(jsonNode?["rowVersion"]?.GetValue<int>(), Is.EqualTo(group.RowVersion));
            Assert.That(jsonNode?["players"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode?["players"]?.AsArray(), Has.Count.EqualTo(3));
            Assert.That(jsonNode?["players"]?[0]?["id"]?.GetValue<Guid>(), Is.EqualTo(group.Players[0].Id));
            Assert.That(jsonNode?["players"]?[0]?["name"]?.GetValue<string>(), Is.EqualTo(group.Players[0].Name));
            Assert.That(jsonNode?["players"]?[1]?["id"]?.GetValue<Guid>(), Is.EqualTo(group.Players[1].Id));
            Assert.That(jsonNode?["players"]?[1]?["name"]?.GetValue<string>(), Is.EqualTo(group.Players[1].Name));
            Assert.That(jsonNode?["players"]?[2]?["id"]?.GetValue<Guid>(), Is.EqualTo(group.Players[2].Id));
            Assert.That(jsonNode?["players"]?[2]?["name"]?.GetValue<string>(), Is.EqualTo(group.Players[2].Name));
        }
    }

    [Test]
    public async Task GetById_ReturnsNotFound_WhenGroupDoesNotExist()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();
        var id = Guid.NewGuid();

        // Act
        var response = await httpClient.GetAsync($"{TichuCounterConstant.Group}/{id}");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        var responseBody = await response.Content.ReadAsStringAsync();
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["title"]?.GetValue<string>(), Is.EqualTo("Not Found"), responseBody);
            Assert.That(jsonNode?["status"]?.GetValue<int>(), Is.EqualTo(404), responseBody);
            Assert.That(jsonNode?["detail"]?.GetValue<string>(), Is.EqualTo($"No Group found for Id '{id}'"), responseBody);
            Assert.That(jsonNode?["customErrorCode"]?.GetValue<string>(), Is.EqualTo("NOT_FOUND"), responseBody);
        }
    }

    #endregion

    #region AddOrUpdate

    [Test]
    public async Task AddOrUpdate_CreatesGroup_WhenItDoesNotExist()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();
        var id = Guid.NewGuid();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Group,
            CreateJsonContent($$"""{"id":"{{id}}","name":"New Group"}""")
        );

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["id"]?.GetValue<Guid>(), Is.EqualTo(id));
            Assert.That(jsonNode?["name"]?.GetValue<string>(), Is.EqualTo("New Group"));
            Assert.That(jsonNode?["created"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["created"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["createdBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["updated"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["updated"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["updatedBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["rowVersion"]?.GetValue<int>(), Is.Not.Null);
            Assert.That(jsonNode?["players"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode?["players"]?.AsArray(), Is.Empty);
            Assert.That(await factory.GetDbContext().Groups.FindAsync(id), Is.Not.Null);
        }
    }

    [Test]
    public async Task AddOrUpdate_UpdatesGroup_WhenItExists()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Player Name" };
        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Old Name", Players = [player] };
        await factory.GetDbContext().Groups.AddAsync(group);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Group,
            CreateJsonContent($$"""{"id":"{{group.Id}}","name":"Updated Name"}""")
        );

        // Assert
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.DoesNotThrow(() => response.EnsureSuccessStatusCode(), responseBody);
        var jsonNode = JsonNode.Parse(responseBody);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(jsonNode?["id"]?.GetValue<Guid>(), Is.EqualTo(group.Id));
            Assert.That(jsonNode?["name"]?.GetValue<string>(), Is.EqualTo("Updated Name"));
            Assert.That(jsonNode?["created"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["created"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["createdBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["updated"]?.GetValue<string>(), Does.Match(ExpectedDateTimeFormat));
            Assert.That(jsonNode?["updated"]?.GetValue<DateTimeOffset>(), Is.Not.Null);
            Assert.That(jsonNode?["updatedBy"]?.GetValue<string>(), Is.Not.Null);
            Assert.That(jsonNode?["rowVersion"]?.GetValue<int>(), Is.Not.Null);
            Assert.That(jsonNode?["players"]?.GetValueKind(), Is.EqualTo(JsonValueKind.Array));
            Assert.That(jsonNode?["players"]?.AsArray(), Has.Count.EqualTo(1));
            Assert.That(jsonNode?["players"]?[0]?["id"]?.GetValue<Guid>(), Is.EqualTo(group.Players[0].Id));
            Assert.That(jsonNode?["players"]?[0]?["name"]?.GetValue<string>(), Is.EqualTo(group.Players[0].Name));
        }

        var dbContext = factory.GetDbContext();
        dbContext.ChangeTracker.Clear();
        Assert.That((await dbContext.Groups.FindAsync(group.Id))?.Name, Is.EqualTo("Updated Name"));
    }

    [Test]
    public async Task AddOrUpdate_ReturnsBadRequest_WhenCreatingGroupWithEmptyName()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();
        var id = Guid.NewGuid();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Group,
            CreateJsonContent($$"""{"id":"{{id}}","name":""}""")
        );

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await factory.GetDbContext().Groups.FindAsync(id), Is.Null);
        }
    }

    [Test]
    public async Task AddOrUpdate_ReturnsBadRequest_WhenUpdatingGroupWithEmptyName()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Existing Name" };
        await factory.GetDbContext().Groups.AddAsync(group);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.PostAsync(
            TichuCounterConstant.Group,
            CreateJsonContent($$"""{"id":"{{group.Id}}","name":""}""")
        );

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        var dbContext = factory.GetDbContext();
        dbContext.ChangeTracker.Clear();
        Assert.That((await dbContext.Groups.FindAsync(group.Id))?.Name, Is.EqualTo("Existing Name"));
    }

    #endregion

    #region Delete

    [Test]
    public async Task Delete_ReturnsNoContent_AndIsIdempotent()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Group" };
        await factory.GetDbContext().Groups.AddAsync(group);
        await factory.GetDbContext().SaveChangesAsync();
        var httpClient = factory.CreateClient();

        // Act
        var firstResponse = await httpClient.DeleteAsync($"{TichuCounterConstant.Group}/{group.Id}");
        var secondResponse = await httpClient.DeleteAsync($"{TichuCounterConstant.Group}/{group.Id}");

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(firstResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(secondResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        }

        var dbContext = factory.GetDbContext();
        dbContext.ChangeTracker.Clear();
        Assert.That(await dbContext.Groups.FindAsync(group.Id), Is.Null);
    }

    [Test]
    public async Task Delete_ReturnsNoContent_WhenGroupDoesNotExist()
    {
        // Arrange
        var factory = TestingWebApplicationFactory.CreateInstance();
        var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.DeleteAsync($"{TichuCounterConstant.Group}/{Guid.NewGuid()}");

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
    }

    #endregion
}
