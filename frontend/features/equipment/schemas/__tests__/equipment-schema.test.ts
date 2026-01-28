import { describe, it, expect } from "vitest";
import { equipmentFormSchema } from "../equipment-schema";

const validData = {
  ramValue: 16,
  ramUnit: "GB" as const,
  storageValue: 512,
  storageUnit: "GB" as const,
  storageType: "SSD" as const,
  usb2Count: 2,
  usb3Count: 2,
  usbCCount: 1,
  weightValue: 5,
  weightUnit: "Kg" as const,
  psuWatts: 500,
  processorName: "Intel Core i7-12700K",
  graphicsCardName: "NVIDIA RTX 3070",
};

describe("equipmentFormSchema", () => {
  it("passes with valid data", () => {
    const result = equipmentFormSchema.safeParse(validData);
    expect(result.success).toBe(true);
  });

  it("fails with negative RAM", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      ramValue: -8,
    });
    expect(result.success).toBe(false);
  });

  it("fails with zero RAM", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      ramValue: 0,
    });
    expect(result.success).toBe(false);
  });

  it("fails with empty processor name", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      processorName: "",
    });
    expect(result.success).toBe(false);
  });

  it("fails with invalid storage type", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      storageType: "NVME",
    });
    expect(result.success).toBe(false);
  });

  it("fails with invalid RAM unit", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      ramUnit: "TB",
    });
    expect(result.success).toBe(false);
  });

  it("fails with negative USB count", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      usb2Count: -1,
    });
    expect(result.success).toBe(false);
  });

  it("fails with non-integer RAM", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      ramValue: 16.5,
    });
    expect(result.success).toBe(false);
  });

  it("fails with processor name exceeding max length", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      processorName: "A".repeat(101),
    });
    expect(result.success).toBe(false);
  });

  it("accepts valid enum values for all units", () => {
    const result = equipmentFormSchema.safeParse({
      ...validData,
      ramUnit: "MB",
      storageUnit: "TB",
      storageType: "HDD",
      weightUnit: "Lb",
    });
    expect(result.success).toBe(true);
  });
});
