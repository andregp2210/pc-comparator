using PCComparator.Domain.Entities;
using PCComparator.Domain.Enums;

namespace PCComparator.Application.Interfaces;

public interface IScoringService
{
    decimal CalculateRAMScore(decimal ramInGB);
    decimal CalculateStorageScore(decimal storageInGB, StorageType storageType);
    decimal CalculateWeightScore(decimal weightInKg);
    decimal CalculateUSBScore(int usb2Count, int usb3Count, int usbCCount);
    decimal CalculatePSUScore(int psuWatts);
    decimal CalculateOverallScore(decimal ramScore, decimal storageScore, decimal weightScore, decimal usbScore, decimal psuScore);
    decimal CalculatePerformanceScore(Equipment equipment);
}
