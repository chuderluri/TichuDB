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
public class PlayerServiceTest
{
    #region GetById

    [Test]
    public async Task GetById_ReturnsPlayerWithGroups_WhenItExists()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);

        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Group" };
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Player", Groups = [group] };
        await dbContext.Players.AddAsync(player);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await service.GetById(player.Id);

        // Assert
        result.Should().BeEquivalentTo(
            player,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .For(x => x.Groups).Exclude(x => x.Players)
                .For(x => x.Groups).Exclude(x => x.PlayerInGroups)
        );
        player.Should().BeEquivalentTo(result);
    }

    [Test]
    public async Task GetById_Throws_WhenPlayerDoesNotExist()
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
            Assert.That(ex.Detail, Is.EqualTo($"No Player found for Id '{id}'"));
            Assert.That(ex.StatusCode, Is.EqualTo(404));
            Assert.That(ex.CustomErrorCode, Is.EqualTo("NOT_FOUND"));
        }
    }

    #endregion

    #region AddOrUpdate

    [Test]
    public async Task AddOrUpdate_AddsPlayer_WhenItDoesNotExist()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);
        var dto = new PlayerAddOrUpdateDto { Id = Guid.NewGuid(), Name = "New Player" };

        // Act
        var result = await service.AddOrUpdate(dto);

        // Assert
        var storedPlayer = await dbContext.Players.FindAsync(dto.Id);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(storedPlayer, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(dto.Id));
            Assert.That(result.Name, Is.EqualTo(dto.Name));
            Assert.That(result.Groups, Is.Not.Null.And.Empty);
            Assert.That(result.RowVersion, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task AddOrUpdate_UpdatesPlayer_WithoutChangingAuditMetadata()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);

        var group = new GroupEntity { Id = Guid.NewGuid(), Name = "Groups Name" };
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Old Name", Groups = [group] };
        await dbContext.Players.AddAsync(player);
        await dbContext.SaveChangesAsync();
        var created = player.Created;
        var createdBy = player.CreatedBy;
        var rowVersion = player.RowVersion;
        var dto = new PlayerAddOrUpdateDto { Id = player.Id, Name = "Updated Name" };

        // Act
        var result = await service.AddOrUpdate(dto);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Name, Is.EqualTo(dto.Name));
            Assert.That(result.Created, Is.EqualTo(created));
            Assert.That(result.CreatedBy, Is.EqualTo(createdBy));
            Assert.That(result.Groups, Is.Not.Null.And.Length.EqualTo(1));
            Assert.That(result.RowVersion, Is.EqualTo(rowVersion + 1));
            Assert.That(player.Name, Is.EqualTo(dto.Name));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Groups[0].Id, Is.EqualTo(group.Id));
            Assert.That(result.Groups[0].Name, Is.EqualTo(group.Name));
        }
    }

    #endregion

    #region Delete

    [Test]
    public async Task Delete_RemovesPlayer_WhenItExists()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);
        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Player" };
        await dbContext.Players.AddAsync(player);
        await dbContext.SaveChangesAsync();

        // Act
        await service.Delete(player.Id);

        // Assert
        dbContext.ChangeTracker.Clear();
        Assert.That(await dbContext.Players.FindAsync(player.Id), Is.Null);
    }

    [Test]
    public async Task Delete_DoesNotThrow_WhenPlayerDoesNotExist()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);
        var id = Guid.NewGuid();

        // Act
        await service.Delete(id);
        await service.Delete(id);

        // Assert
        Assert.That(await dbContext.Players.FindAsync(id), Is.Null);
    }

    #endregion

    private static PlayerService CreateService(TichuCounterDbContext? dbContext = null)
    {
        return new PlayerService(dbContext ?? InMemoryDbContext.Create());
    }
}
