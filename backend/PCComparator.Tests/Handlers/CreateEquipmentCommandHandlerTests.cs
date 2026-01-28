using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using PCComparator.Application.Features.Equipment.Commands.CreateEquipment;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;
using PCComparator.Domain.Entities;
using PCComparator.Domain.Enums;

namespace PCComparator.Tests.Handlers;

public class CreateEquipmentCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<IScoringService> _scoringServiceMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly CreateEquipmentCommandHandler _sut;
    private readonly List<Equipment> _addedEquipment = new();

    public CreateEquipmentCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _scoringServiceMock = new Mock<IScoringService>();
        _cacheServiceMock = new Mock<ICacheService>();

        var dbSetMock = new Mock<DbSet<Equipment>>();
        dbSetMock.Setup(d => d.Add(It.IsAny<Equipment>()))
            .Callback<Equipment>(e => _addedEquipment.Add(e));

        _contextMock.Setup(c => c.Equipment).Returns(dbSetMock.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _scoringServiceMock.Setup(s => s.CalculatePerformanceScore(It.IsAny<Equipment>()))
            .Returns(75.5m);

        _sut = new CreateEquipmentCommandHandler(
            _contextMock.Object,
            _scoringServiceMock.Object,
            _cacheServiceMock.Object
        );
    }

    private static CreateEquipmentCommand CreateValidCommand() => new(
        RAMValue: 16,
        RAMUnit: RAMUnit.GB,
        StorageValue: 512,
        StorageUnit: StorageUnit.GB,
        StorageType: StorageType.SSD,
        USB2Count: 2,
        USB3Count: 2,
        USBCCount: 1,
        WeightValue: 5,
        WeightUnit: WeightUnit.Kg,
        PSUWatts: 500,
        ProcessorName: "Intel Core i7",
        GraphicsCardName: "RTX 3070"
    );

    [Fact]
    public async Task Handle_ValidCommand_CreatesEntity()
    {
        var command = CreateValidCommand();

        var result = await _sut.Handle(command, CancellationToken.None);

        _addedEquipment.Should().HaveCount(1);
        result.ProcessorName.Should().Be("Intel Core i7");
        result.RAMValue.Should().Be(16);
    }

    [Fact]
    public async Task Handle_ValidCommand_CalculatesPerformanceScore()
    {
        var command = CreateValidCommand();

        await _sut.Handle(command, CancellationToken.None);

        _scoringServiceMock.Verify(
            s => s.CalculatePerformanceScore(It.IsAny<Equipment>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ValidCommand_SavesChanges()
    {
        var command = CreateValidCommand();

        await _sut.Handle(command, CancellationToken.None);

        _contextMock.Verify(
            c => c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ValidCommand_InvalidatesCache()
    {
        var command = CreateValidCommand();

        await _sut.Handle(command, CancellationToken.None);

        _cacheServiceMock.Verify(
            c => c.RemoveByPrefix("equipment:list:"),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsCorrectResponse()
    {
        var command = CreateValidCommand();

        var result = await _sut.Handle(command, CancellationToken.None);

        result.RAMUnit.Should().Be("GB");
        result.StorageUnit.Should().Be("GB");
        result.StorageType.Should().Be("SSD");
        result.WeightUnit.Should().Be("Kg");
        result.PerformanceScore.Should().Be(75.5m);
    }

    [Fact]
    public async Task Handle_ScoringServiceCalledWithCorrectEquipment()
    {
        var command = CreateValidCommand();

        await _sut.Handle(command, CancellationToken.None);

        _scoringServiceMock.Verify(
            s => s.CalculatePerformanceScore(It.Is<Equipment>(e =>
                e.RAMValue == 16 &&
                e.RAMUnit == RAMUnit.GB &&
                e.ProcessorName == "Intel Core i7"
            )),
            Times.Once
        );
    }
}
