using FluentAssertions;
using Moq;
using PCComparator.Application.Features.Equipment.Commands.DeleteEquipment;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;
using PCComparator.Domain.Entities;
using PCComparator.Domain.Exceptions;
using PCComparator.Tests.Helpers;

namespace PCComparator.Tests.Handlers;

public class DeleteEquipmentCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly DeleteEquipmentCommandHandler _sut;
    private readonly List<Equipment> _equipmentData;

    public DeleteEquipmentCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _cacheServiceMock = new Mock<ICacheService>();
        _equipmentData = new List<Equipment>();

        SetupDbSet();

        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _sut = new DeleteEquipmentCommandHandler(_contextMock.Object, _cacheServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidId_SoftDeletes()
    {
        var equipment = EquipmentFactory.CreateDefault();
        SetId(equipment, 1);
        _equipmentData.Add(equipment);
        SetupDbSet();

        var command = new DeleteEquipmentCommand(1);
        await _sut.Handle(command, CancellationToken.None);

        equipment.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ValidId_SavesChanges()
    {
        var equipment = EquipmentFactory.CreateDefault();
        SetId(equipment, 1);
        _equipmentData.Add(equipment);
        SetupDbSet();

        var command = new DeleteEquipmentCommand(1);
        await _sut.Handle(command, CancellationToken.None);

        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidId_InvalidatesCache()
    {
        var equipment = EquipmentFactory.CreateDefault();
        SetId(equipment, 1);
        _equipmentData.Add(equipment);
        SetupDbSet();

        var command = new DeleteEquipmentCommand(1);
        await _sut.Handle(command, CancellationToken.None);

        _cacheServiceMock.Verify(c => c.RemoveByPrefix("equipment:list:"), Times.Once);
        _cacheServiceMock.Verify(c => c.Remove("equipment:1"), Times.Once);
    }

    [Fact]
    public async Task Handle_NotFound_ThrowsNotFoundException()
    {
        var command = new DeleteEquipmentCommand(999);

        var act = () => _sut.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_AlreadyDeleted_ThrowsNotFoundException()
    {
        var equipment = EquipmentFactory.CreateDefault();
        SetId(equipment, 1);
        equipment.SoftDelete();
        _equipmentData.Add(equipment);
        SetupDbSet();

        var command = new DeleteEquipmentCommand(1);

        var act = () => _sut.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    private void SetupDbSet()
    {
        var dbSetMock = MockDbSetFactory.Create(_equipmentData);
        _contextMock.Setup(c => c.Equipment).Returns(dbSetMock.Object);
    }

    private static void SetId(Equipment equipment, int id)
    {
        var prop = typeof(Equipment).GetProperty("Id")!;
        prop.SetValue(equipment, id);
    }
}
