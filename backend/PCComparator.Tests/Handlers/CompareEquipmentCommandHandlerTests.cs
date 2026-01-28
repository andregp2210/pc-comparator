using FluentAssertions;
using Moq;
using PCComparator.Application.Features.Comparison.Commands.CompareEquipment;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;
using PCComparator.Domain.Entities;
using PCComparator.Domain.Exceptions;
using PCComparator.Tests.Helpers;

namespace PCComparator.Tests.Handlers;

public class CompareEquipmentCommandHandlerTests
{
    private readonly IScoringService _scoringService = new ScoringService();
    private readonly CompareEquipmentCommandHandler _sut;
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly List<Equipment> _equipmentData;

    public CompareEquipmentCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _equipmentData = new List<Equipment>();

        var dbSetMock = MockDbSetFactory.Create(_equipmentData);
        _contextMock.Setup(c => c.Equipment).Returns(dbSetMock.Object);

        _sut = new CompareEquipmentCommandHandler(_contextMock.Object, _scoringService);
    }

    [Fact]
    public async Task Handle_SameId_ThrowsValidationException()
    {
        var command = new CompareEquipmentCommand(1, 1);

        var act = () => _sut.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task Handle_Equipment1NotFound_ThrowsNotFoundException()
    {
        var eq2 = EquipmentFactory.CreateDefault();
        SetId(eq2, 2);
        _equipmentData.Add(eq2);
        RefreshDbSet();

        var command = new CompareEquipmentCommand(1, 2);

        var act = () => _sut.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_Equipment2NotFound_ThrowsNotFoundException()
    {
        var eq1 = EquipmentFactory.CreateDefault();
        SetId(eq1, 1);
        _equipmentData.Add(eq1);
        RefreshDbSet();

        var command = new CompareEquipmentCommand(1, 2);

        var act = () => _sut.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_TwoValidEquipment_ReturnsComparisonWithCorrectIds()
    {
        var eq1 = EquipmentFactory.CreateDefault();
        var eq2 = EquipmentFactory.CreateHighRAM();
        SetId(eq1, 1);
        SetId(eq2, 2);
        _equipmentData.AddRange(new[] { eq1, eq2 });
        RefreshDbSet();

        var command = new CompareEquipmentCommand(1, 2);
        var result = await _sut.Handle(command, CancellationToken.None);

        result.Equipment1Id.Should().Be(1);
        result.Equipment2Id.Should().Be(2);
        result.Breakdown.Should().NotBeNull();
        result.OverallScores.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_HigherSpecEquipmentWins()
    {
        var eq1 = EquipmentFactory.CreateHeavyWeight();
        var eq2 = EquipmentFactory.CreateHighRAM();
        SetId(eq1, 1);
        SetId(eq2, 2);
        _equipmentData.AddRange(new[] { eq1, eq2 });
        RefreshDbSet();

        var command = new CompareEquipmentCommand(1, 2);
        var result = await _sut.Handle(command, CancellationToken.None);

        result.Winner.Should().Be(2);
        result.OverallScores.Equipment2.Should().BeGreaterThan(result.OverallScores.Equipment1);
    }

    [Fact]
    public async Task Handle_IdenticalEquipment_TieResult()
    {
        var eq1 = EquipmentFactory.CreateDefault();
        var eq2 = EquipmentFactory.CreateDefault();
        SetId(eq1, 1);
        SetId(eq2, 2);
        _equipmentData.AddRange(new[] { eq1, eq2 });
        RefreshDbSet();

        var command = new CompareEquipmentCommand(1, 2);
        var result = await _sut.Handle(command, CancellationToken.None);

        result.Winner.Should().Be(0);
    }

    [Fact]
    public async Task Handle_DeletedEquipment_ThrowsNotFoundException()
    {
        var eq1 = EquipmentFactory.CreateDefault();
        SetId(eq1, 1);
        eq1.SoftDelete();
        var eq2 = EquipmentFactory.CreateDefault();
        SetId(eq2, 2);
        _equipmentData.AddRange(new[] { eq1, eq2 });
        RefreshDbSet();

        var command = new CompareEquipmentCommand(1, 2);

        var act = () => _sut.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    private static void SetId(Equipment equipment, int id)
    {
        var prop = typeof(Equipment).GetProperty("Id")!;
        prop.SetValue(equipment, id);
    }

    private void RefreshDbSet()
    {
        var dbSetMock = MockDbSetFactory.Create(_equipmentData);
        _contextMock.Setup(c => c.Equipment).Returns(dbSetMock.Object);
    }
}
