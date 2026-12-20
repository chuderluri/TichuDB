using AwesomeAssertions;
using TichuCounter.Data;
using TichuCounter.Model;
using TichuCounter.Model.Dto;
using TichuCounter.Model.Entity;
using TichuCounter.Service;
using TichuCounterTest.TestUtil;

namespace TichuCounterTest.Service;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class GroupServiceTest
{
    #region GetById

    [Test]
    public async Task GetById_ReturnsGroupWithPlayers_WhenItExists()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);

        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Player" };
        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Group", Players = [player] };
        await dbContext.Groups.AddAsync(group);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await service.GetById(group.Id);

        // Assert
        result.Should().BeEquivalentTo(
            group,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .For(x => x.Players).Exclude(x => x.Groups)
                .For(x => x.Players).Exclude(x => x.PlayerInGroups)
        );
        group.Should().BeEquivalentTo(result);
    }

    [Test]
    public async Task GetById_Throws_WhenGroupDoesNotExist()
    {
        // Arrange
        var service = CreateService();
        var id = Guid.NewGuid();

        // Act
        // Assert
        var ex = await Assert.ThrowsAsync<ErrorResponseException>(() => service.GetById(id));
        Assert.That(ex, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(ex.Title, Is.EqualTo("Not Found"));
            Assert.That(ex.Detail, Is.EqualTo($"No Group found for Id '{id}'"));
            Assert.That(ex.StatusCode, Is.EqualTo(404));
            Assert.That(ex.CustomErrorCode, Is.EqualTo("NOT_FOUND"));
        }
    }

    #endregion

    #region AddOrUpdate

    [Test]
    public async Task AddOrUpdate_AddsGroup_WhenItDoesNotExist()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);
        var dto = new GroupAddOrUpdateDto { Id = Guid.NewGuid(), Name = "New Group" };

        // Act
        var result = await service.AddOrUpdate(dto);

        // Assert
        var storedGroup = await dbContext.Groups.FindAsync(dto.Id);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(storedGroup, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(dto.Id));
            Assert.That(result.Name, Is.EqualTo(dto.Name));
            Assert.That(result.Players, Is.Not.Null.And.Empty);
            Assert.That(result.RowVersion, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task AddOrUpdate_UpdatesGroup_WithoutChangingAuditMetadata()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Player" };
        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Old Name", Players = [player] };
        await dbContext.Groups.AddAsync(group);
        await dbContext.SaveChangesAsync();
        var created = group.Created;
        var createdBy = group.CreatedBy;
        var rowVersion = group.RowVersion;
        var dto = new GroupAddOrUpdateDto { Id = group.Id, Name = "Updated Name" };

        // Act
        var result = await service.AddOrUpdate(dto);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Name, Is.EqualTo(dto.Name));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.CreatedBy, Is.EqualTo(createdBy));
            Assert.That(result.Players, Is.Not.Null.And.Length.EqualTo(1));
            Assert.That(result.RowVersion, Is.EqualTo(rowVersion + 1));
            Assert.That(group.Name, Is.EqualTo(dto.Name));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Players[0].Id, Is.EqualTo(player.Id));
            Assert.That(result.Players[0].Name, Is.EqualTo(player.Name));
        }
    }

    #endregion

    #region Delete

    [Test]
    public async Task Delete_RemovesGroup_WhenItExists()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);
        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Group" };
        await dbContext.Groups.AddAsync(group);
        await dbContext.SaveChangesAsync();

        // Act
        await service.Delete(group.Id);

        // Assert
        dbContext.ChangeTracker.Clear();
        Assert.That(await dbContext.Groups.FindAsync(group.Id), Is.Null);
    }

    [Test]
    public async Task Delete_DoesNotThrow_WhenGroupDoesNotExist()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);
        var id = Guid.NewGuid();

        // Act
        await service.Delete(id);
        await service.Delete(id);

        // Assert
        Assert.That(await dbContext.Groups.FindAsync(id), Is.Null);
    }

    #endregion

    private static GroupService CreateService(TichuCounterDbContext? dbContext = null)
    {
        return new GroupService(dbContext ?? InMemoryDbContext.Create());
    }
}
