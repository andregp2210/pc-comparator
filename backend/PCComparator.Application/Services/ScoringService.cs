using PCComparator.Application.Interfaces;
using PCComparator.Domain.Enums;

namespace PCComparator.Application.Services;

public class ScoringService : IScoringService
{
    public decimal CalculateRAMScore(decimal ramInGB)
    {
        // Formula: (RAMSizeGB / 32) * 100
        return Math.Min((ramInGB / 32m) * 100m, 100m);
    }

    public decimal CalculateStorageScore(decimal storageInGB, StorageType storageType)
    {
        // Formula: ((StorageSizeGB / 4000) * 100 * 0.7) + (SSD ? 20 : 0)
        var baseScore = (storageInGB / 4000m) * 100m * 0.7m;
        var typeBonus = storageType == StorageType.SSD ? 20m : 0m;
        return Math.Min(baseScore + typeBonus, 100m);
    }

    public decimal CalculateWeightScore(decimal weightInKg)
    {
        // Formula: 100 - ((WeightKG / 25) * 100)
        // Lower weight is better
        var score = 100m - ((weightInKg / 25m) * 100m);
        return Math.Max(score, 0m);
    }

    public decimal CalculateUSBScore(int usb2Count, int usb3Count, int usbCCount)
    {
        // Formula: MIN((USB-C * 10) + (USB3 * 5) + (USB2 * 2), 100)
        var score = (usbCCount * 10) + (usb3Count * 5) + (usb2Count * 2);
        return Math.Min(score, 100m);
    }

    public decimal CalculatePSUScore(int psuWatts)
    {
        // Formula: (PSUWatts / 1000) * 100
        return Math.Min((psuWatts / 1000m) * 100m, 100m);
    }

    public decimal CalculateOverallScore(
        decimal ramScore,
        decimal storageScore,
        decimal weightScore,
        decimal usbScore,
        decimal psuScore)
    {
        // Overall = (RAM * 0.20) + (Storage * 0.25) + (Weight * 0.15) + (USB * 0.15) + (PSU * 0.25)
        return Math.Round(
            (ramScore * 0.20m) +
            (storageScore * 0.25m) +
            (weightScore * 0.15m) +
            (usbScore * 0.15m) +
            (psuScore * 0.25m),
            2
        );
    }

    public decimal CalculatePerformanceScore(Domain.Entities.Equipment equipment)
    {
        var ramScore = CalculateRAMScore(equipment.GetRAMInGB());
        var storageScore = CalculateStorageScore(equipment.GetStorageInGB(), equipment.StorageType);
        var weightScore = CalculateWeightScore(equipment.GetWeightInKg());
        var usbScore = CalculateUSBScore(equipment.USB2Count, equipment.USB3Count, equipment.USBCCount);
        var psuScore = CalculatePSUScore(equipment.PSUWatts);

        return CalculateOverallScore(ramScore, storageScore, weightScore, usbScore, psuScore);
    }
}
