using AutoFixture;
using AwesomeAssertions;
using TichuCounter.Model.Dto;
using TichuCounter.Model.Entity;
using TichuCounter.Model.Mapper;
using TichuCounterTest.TestUtil;

namespace TichuCounterTest.Model;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class ObjectMapperTest
{
    #region Group

    [Test]
    public void Group_Entity_To_Dto()
    {
        // Arrange
        var entity = CreateGroupEntity();

        // Act
        var dto = ObjectMapper.ToGroupDto(entity);

        // Assert
        dto.Should().BeEquivalentTo(
            entity,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .Excluding(x => x.Players)
        );
        entity.Should().BeEquivalentTo(dto);
    }

    [Test]
    public void Group_Entity_To_GroupWithPlayersDto()
    {
        // Arrange
        var player = CreatePlayerEntity();
        var entity = CreateGroupEntity();
        entity.Players = [player];

        // Act
        var dto = ObjectMapper.ToGroupWithPlayersDto(entity);

        // Assert
        dto.Should().BeEquivalentTo(
            entity,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .Excluding(x => x.Players)
        );
        entity.Should().BeEquivalentTo(dto);
    }

    [Test]
    public void Group_Dto_To_Entity()
    {
        // Arrange
        var dto = TestModelFactory.Create<GroupAddOrUpdateDto>();

        // Act
        var entity = ObjectMapper.ToGroupEntity(dto);

        // Assert
        dto.Should().BeEquivalentTo(
            entity,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .Excluding(x => x.Players)
                .Excluding(x => x.Created)
                .Excluding(x => x.CreatedBy)
                .Excluding(x => x.Updated)
                .Excluding(x => x.UpdatedBy)
                .Excluding(x => x.RowVersion)
        );
        entity.Should().BeEquivalentTo(dto);
        Assert.That(entity.Players, Is.Not.Null.And.Empty);
    }

    #endregion

    #region Player

    [Test]
    public void Player_Entity_To_Dto()
    {
        // Arrange
        var entity = CreatePlayerEntity();

        // Act
        var dto = ObjectMapper.ToPlayerDto(entity);

        // Assert
        dto.Should().BeEquivalentTo(
            entity,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .Excluding(x => x.Groups)
        );
        entity.Should().BeEquivalentTo(dto);
    }

    [Test]
    public void Player_Entity_To_GroupWithPlayersDto()
    {
        // Arrange
        var group = CreateGroupEntity();
        var entity = CreatePlayerEntity();
        entity.Groups = [group];

        // Act
        var dto = ObjectMapper.ToPlayerWithGroupsDto(entity);

        // Assert
        dto.Should().BeEquivalentTo(
            entity,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .For(x => x.Groups).Exclude(x => x.PlayerInGroups)
                .For(x => x.Groups).Exclude(x => x.Players)
        );
        entity.Should().BeEquivalentTo(dto);
    }

    [Test]
    public void Player_Dto_To_Entity()
    {
        // Arrange
        var dto = TestModelFactory.Create<PlayerAddOrUpdateDto>();

        // Act
        var entity = ObjectMapper.ToPlayerEntity(dto);

        // Assert
        dto.Should().BeEquivalentTo(
            entity,
            cfg => cfg
                .Excluding(x => x.PlayerInGroups)
                .Excluding(x => x.Groups)
                .Excluding(x => x.Created)
                .Excluding(x => x.CreatedBy)
                .Excluding(x => x.Updated)
                .Excluding(x => x.UpdatedBy)
                .Excluding(x => x.RowVersion)
        );
        entity.Should().BeEquivalentTo(dto);
    }

    #endregion

    #region Util

    private static GroupEntity CreateGroupEntity() => TestModelFactory.AutoFixture.Build<GroupEntity>()
        .Without(entity => entity.PlayerInGroups)
        .Without(entity => entity.Players)
        .Create();

    private static PlayerEntity CreatePlayerEntity() => TestModelFactory.AutoFixture.Build<PlayerEntity>()
        .Without(entity => entity.PlayerInGroups)
        .Without(entity => entity.Groups)
        .Create();

    #endregion
}
