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
    public async Task GetById_ReturnsPlayer_WhenItExists()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);

        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Player" };
        await dbContext.Players.AddAsync(player);
        await dbContext.SaveChangesAsync();

        // Act
        var result = await service.GetById(player.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result!.Id, Is.EqualTo(player.Id));
            Assert.That(result.Name, Is.EqualTo(player.Name));
            Assert.That(result.RowVersion, Is.EqualTo(player.RowVersion));
        }
    }

    [Test]
    public async Task GetById_Throws_WhenPlayerDoesNotExist()
    {
        // Arrange
        var service = CreateService();

        // Act
        // Assert
        var ex = await Assert.ThrowsAsync<ErrorResponseException>(() => service.GetById(Guid.NewGuid()));
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex.Title, Is.EqualTo("Not Found"));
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
            Assert.That(result.RowVersion, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task AddOrUpdate_UpdatesPlayer_WithoutChangingAuditMetadata()
    {
        // Arrange
        await using var dbContext = InMemoryDbContext.Create();
        var service = CreateService(dbContext);

        var player = new PlayerEntity { Id = Guid.NewGuid(), Name = "Old Name" };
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
            Assert.That(result.RowVersion, Is.EqualTo(rowVersion + 1));
            Assert.That(player.Name, Is.EqualTo(dto.Name));
        }
    }

    #endregion

    private static PlayerService CreateService(TichuCounterDbContext? dbContext = null)
    {
        return new PlayerService(dbContext ?? InMemoryDbContext.Create());
    }
}
