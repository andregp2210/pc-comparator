using PCComparator.Domain.Entities;
using PCComparator.Domain.Enums;

namespace PCComparator.Tests.Helpers;

public static class EquipmentFactory
{
    public static Equipment CreateDefault()
    {
        return Equipment.Create(
            ramValue: 16,
            ramUnit: RAMUnit.GB,
            storageValue: 512,
            storageUnit: StorageUnit.GB,
            storageType: StorageType.SSD,
            usb2Count: 2,
            usb3Count: 2,
            usbCCount: 1,
            weightValue: 5,
            weightUnit: WeightUnit.Kg,
            psuWatts: 500,
            processorName: "Intel Core i7-12700K",
            graphicsCardName: "NVIDIA RTX 3070"
        );
    }

    public static Equipment CreateHighRAM()
    {
        return Equipment.Create(
            ramValue: 64,
            ramUnit: RAMUnit.GB,
            storageValue: 2,
            storageUnit: StorageUnit.TB,
            storageType: StorageType.SSD,
            usb2Count: 4,
            usb3Count: 4,
            usbCCount: 2,
            weightValue: 10,
            weightUnit: WeightUnit.Kg,
            psuWatts: 850,
            processorName: "AMD Ryzen 9 7950X",
            graphicsCardName: "NVIDIA RTX 4090"
        );
    }

    public static Equipment CreateHeavyWeight()
    {
        return Equipment.Create(
            ramValue: 8,
            ramUnit: RAMUnit.GB,
            storageValue: 256,
            storageUnit: StorageUnit.GB,
            storageType: StorageType.HDD,
            usb2Count: 2,
            usb3Count: 0,
            usbCCount: 0,
            weightValue: 20,
            weightUnit: WeightUnit.Kg,
            psuWatts: 300,
            processorName: "Intel Core i3-10100",
            graphicsCardName: "Intel UHD 630"
        );
    }

    public static Equipment CreateWithRAM(decimal ramValue, RAMUnit ramUnit)
    {
        return Equipment.Create(
            ramValue: ramValue,
            ramUnit: ramUnit,
            storageValue: 512,
            storageUnit: StorageUnit.GB,
            storageType: StorageType.SSD,
            usb2Count: 2,
            usb3Count: 2,
            usbCCount: 1,
            weightValue: 5,
            weightUnit: WeightUnit.Kg,
            psuWatts: 500,
            processorName: "Test Processor",
            graphicsCardName: "Test GPU"
        );
    }

    public static Equipment CreateWithStorage(decimal storageValue, StorageUnit storageUnit, StorageType storageType)
    {
        return Equipment.Create(
            ramValue: 16,
            ramUnit: RAMUnit.GB,
            storageValue: storageValue,
            storageUnit: storageUnit,
            storageType: storageType,
            usb2Count: 2,
            usb3Count: 2,
            usbCCount: 1,
            weightValue: 5,
            weightUnit: WeightUnit.Kg,
            psuWatts: 500,
            processorName: "Test Processor",
            graphicsCardName: "Test GPU"
        );
    }

    public static Equipment CreateWithWeight(decimal weightValue, WeightUnit weightUnit)
    {
        return Equipment.Create(
            ramValue: 16,
            ramUnit: RAMUnit.GB,
            storageValue: 512,
            storageUnit: StorageUnit.GB,
            storageType: StorageType.SSD,
            usb2Count: 2,
            usb3Count: 2,
            usbCCount: 1,
            weightValue: weightValue,
            weightUnit: weightUnit,
            psuWatts: 500,
            processorName: "Test Processor",
            graphicsCardName: "Test GPU"
        );
    }

    public static Equipment CreateWithUSB(int usb2, int usb3, int usbC)
    {
        return Equipment.Create(
            ramValue: 16,
            ramUnit: RAMUnit.GB,
            storageValue: 512,
            storageUnit: StorageUnit.GB,
            storageType: StorageType.SSD,
            usb2Count: usb2,
            usb3Count: usb3,
            usbCCount: usbC,
            weightValue: 5,
            weightUnit: WeightUnit.Kg,
            psuWatts: 500,
            processorName: "Test Processor",
            graphicsCardName: "Test GPU"
        );
    }

    public static Equipment CreateWithPSU(int psuWatts)
    {
        return Equipment.Create(
            ramValue: 16,
            ramUnit: RAMUnit.GB,
            storageValue: 512,
            storageUnit: StorageUnit.GB,
            storageType: StorageType.SSD,
            usb2Count: 2,
            usb3Count: 2,
            usbCCount: 1,
            weightValue: 5,
            weightUnit: WeightUnit.Kg,
            psuWatts: psuWatts,
            processorName: "Test Processor",
            graphicsCardName: "Test GPU"
        );
    }
}
