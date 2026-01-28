using FluentAssertions;
using PCComparator.Application.Services;
using PCComparator.Domain.Enums;
using PCComparator.Tests.Helpers;

namespace PCComparator.Tests.Services;

public class ScoringServiceTests
{
    private readonly ScoringService _sut = new();

    // --- CalculateRAMScore ---

    [Theory]
    [InlineData(8, 25)]
    [InlineData(16, 50)]
    [InlineData(32, 100)]
    public void CalculateRAMScore_GivenRAMInGB_ReturnsExpectedScore(decimal ramGB, decimal expected)
    {
        var result = _sut.CalculateRAMScore(ramGB);
        result.Should().Be(expected);
    }

    [Fact]
    public void CalculateRAMScore_64GB_CapsAt100()
    {
        var result = _sut.CalculateRAMScore(64);
        result.Should().Be(100m);
    }

    [Fact]
    public void CalculateRAMScore_0GB_ReturnsZero()
    {
        var result = _sut.CalculateRAMScore(0);
        result.Should().Be(0m);
    }

    // --- CalculateStorageScore ---

    [Fact]
    public void CalculateStorageScore_SSD_IncludesBonus()
    {
        var result = _sut.CalculateStorageScore(512, StorageType.SSD);
        var expectedBase = (512m / 4000m) * 100m * 0.7m;
        result.Should().Be(Math.Min(expectedBase + 20m, 100m));
    }

    [Fact]
    public void CalculateStorageScore_HDD_NoBonus()
    {
        var result = _sut.CalculateStorageScore(512, StorageType.HDD);
        var expectedBase = (512m / 4000m) * 100m * 0.7m;
        result.Should().Be(expectedBase);
    }

    [Fact]
    public void CalculateStorageScore_LargeCapacity_CapsAt100()
    {
        var result = _sut.CalculateStorageScore(8000, StorageType.SSD);
        result.Should().Be(100m);
    }

    // --- CalculateWeightScore ---

    [Fact]
    public void CalculateWeightScore_0Kg_Returns100()
    {
        var result = _sut.CalculateWeightScore(0);
        result.Should().Be(100m);
    }

    [Fact]
    public void CalculateWeightScore_25Kg_Returns0()
    {
        var result = _sut.CalculateWeightScore(25);
        result.Should().Be(0m);
    }

    [Fact]
    public void CalculateWeightScore_LighterIsBetter()
    {
        var light = _sut.CalculateWeightScore(2);
        var heavy = _sut.CalculateWeightScore(10);
        light.Should().BeGreaterThan(heavy);
    }

    [Fact]
    public void CalculateWeightScore_Over25Kg_CapsAt0()
    {
        var result = _sut.CalculateWeightScore(30);
        result.Should().Be(0m);
    }

    // --- CalculateUSBScore ---

    [Fact]
    public void CalculateUSBScore_WeightedFormula()
    {
        // USB-C×10 + USB3×5 + USB2×2
        var result = _sut.CalculateUSBScore(usb2Count: 2, usb3Count: 2, usbCCount: 1);
        result.Should().Be((1 * 10) + (2 * 5) + (2 * 2)); // 24
    }

    [Fact]
    public void CalculateUSBScore_CapsAt100()
    {
        var result = _sut.CalculateUSBScore(usb2Count: 10, usb3Count: 10, usbCCount: 10);
        result.Should().Be(100m);
    }

    [Fact]
    public void CalculateUSBScore_NoPorts_ReturnsZero()
    {
        var result = _sut.CalculateUSBScore(0, 0, 0);
        result.Should().Be(0m);
    }

    // --- CalculatePSUScore ---

    [Theory]
    [InlineData(500, 50)]
    [InlineData(1000, 100)]
    [InlineData(750, 75)]
    public void CalculatePSUScore_LinearScaling(int watts, decimal expected)
    {
        var result = _sut.CalculatePSUScore(watts);
        result.Should().Be(expected);
    }

    [Fact]
    public void CalculatePSUScore_Over1000W_CapsAt100()
    {
        var result = _sut.CalculatePSUScore(1500);
        result.Should().Be(100m);
    }

    // --- CalculateOverallScore ---

    [Fact]
    public void CalculateOverallScore_WeightsSumTo100Percent()
    {
        // All scores at 100 → overall should be 100
        var result = _sut.CalculateOverallScore(100, 100, 100, 100, 100);
        result.Should().Be(100m);
    }

    [Fact]
    public void CalculateOverallScore_CorrectWeights()
    {
        // RAM=20%, Storage=25%, Weight=15%, USB=15%, PSU=25%
        var result = _sut.CalculateOverallScore(
            ramScore: 50,
            storageScore: 60,
            weightScore: 70,
            usbScore: 80,
            psuScore: 90
        );

        var expected = Math.Round(
            (50m * 0.20m) + (60m * 0.25m) + (70m * 0.15m) + (80m * 0.15m) + (90m * 0.25m),
            2
        );

        result.Should().Be(expected);
    }

    [Fact]
    public void CalculateOverallScore_AllZero_ReturnsZero()
    {
        var result = _sut.CalculateOverallScore(0, 0, 0, 0, 0);
        result.Should().Be(0m);
    }

    // --- CalculatePerformanceScore ---

    [Fact]
    public void CalculatePerformanceScore_IntegratesWithEquipment()
    {
        var equipment = EquipmentFactory.CreateDefault();
        var result = _sut.CalculatePerformanceScore(equipment);

        // Manually compute expected
        var ramScore = _sut.CalculateRAMScore(equipment.GetRAMInGB());
        var storageScore = _sut.CalculateStorageScore(equipment.GetStorageInGB(), equipment.StorageType);
        var weightScore = _sut.CalculateWeightScore(equipment.GetWeightInKg());
        var usbScore = _sut.CalculateUSBScore(equipment.USB2Count, equipment.USB3Count, equipment.USBCCount);
        var psuScore = _sut.CalculatePSUScore(equipment.PSUWatts);
        var expected = _sut.CalculateOverallScore(ramScore, storageScore, weightScore, usbScore, psuScore);

        result.Should().Be(expected);
    }

    [Fact]
    public void CalculatePerformanceScore_HighRAM_ReturnsHigherThanLowRAM()
    {
        var highRAM = EquipmentFactory.CreateHighRAM();
        var lowRAM = EquipmentFactory.CreateHeavyWeight();

        var highScore = _sut.CalculatePerformanceScore(highRAM);
        var lowScore = _sut.CalculatePerformanceScore(lowRAM);

        highScore.Should().BeGreaterThan(lowScore);
    }

    [Fact]
    public void CalculatePerformanceScore_MBConversion()
    {
        var equipment = EquipmentFactory.CreateWithRAM(512, RAMUnit.MB);
        var result = _sut.CalculatePerformanceScore(equipment);

        // 512 MB = 0.5 GB → RAM score = (0.5/32)*100 = 1.5625
        result.Should().BeGreaterThan(0);
    }
}
