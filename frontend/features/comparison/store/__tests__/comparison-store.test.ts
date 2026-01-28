import { describe, it, expect, beforeEach } from "vitest";
import { useComparisonStore } from "../comparison-store";
import type { Equipment } from "@/shared/types/api.types";

const mockEquipment1: Equipment = {
  id: 1,
  ramValue: 16,
  ramUnit: "GB",
  storageValue: 512,
  storageUnit: "GB",
  storageType: "SSD",
  usb2Count: 2,
  usb3Count: 2,
  usbCCount: 1,
  weightValue: 5,
  weightUnit: "Kg",
  psuWatts: 500,
  processorName: "Intel Core i7",
  graphicsCardName: "RTX 3070",
  ramInGB: 16,
  storageInGB: 512,
  weightInKg: 5,
  weightDisplay: "5.00 kg",
  performanceScore: 75,
  createdAt: "2026-01-01T00:00:00Z",
  updatedAt: "2026-01-01T00:00:00Z",
};

const mockEquipment2: Equipment = {
  ...mockEquipment1,
  id: 2,
  processorName: "AMD Ryzen 9",
};

const mockEquipment3: Equipment = {
  ...mockEquipment1,
  id: 3,
  processorName: "Intel Core i9",
};

describe("useComparisonStore", () => {
  beforeEach(() => {
    useComparisonStore.setState({
      slot1: null,
      slot2: null,
      canCompare: false,
    });
  });

  describe("addToSlot", () => {
    it("fills slot1 first", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);

      const state = useComparisonStore.getState();
      expect(state.slot1).toEqual(mockEquipment1);
      expect(state.slot2).toBeNull();
    });

    it("fills slot2 second when slot1 is taken", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      useComparisonStore.getState().addToSlot(mockEquipment2);

      const state = useComparisonStore.getState();
      expect(state.slot1).toEqual(mockEquipment1);
      expect(state.slot2).toEqual(mockEquipment2);
      expect(state.canCompare).toBe(true);
    });

    it("ignores duplicate equipment", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      useComparisonStore.getState().addToSlot(mockEquipment1);

      const state = useComparisonStore.getState();
      expect(state.slot1).toEqual(mockEquipment1);
      expect(state.slot2).toBeNull();
    });

    it("ignores equipment already in slot2", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      useComparisonStore.getState().addToSlot(mockEquipment2);
      useComparisonStore.getState().addToSlot(mockEquipment2);

      const state = useComparisonStore.getState();
      expect(state.slot1).toEqual(mockEquipment1);
      expect(state.slot2).toEqual(mockEquipment2);
    });

    it("replaces slot1 when both slots are full", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      useComparisonStore.getState().addToSlot(mockEquipment2);
      useComparisonStore.getState().addToSlot(mockEquipment3);

      const state = useComparisonStore.getState();
      expect(state.slot1).toEqual(mockEquipment3);
      expect(state.slot2).toEqual(mockEquipment2);
    });

    it("sets canCompare=true when both slots filled", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      expect(useComparisonStore.getState().canCompare).toBe(false);

      useComparisonStore.getState().addToSlot(mockEquipment2);
      expect(useComparisonStore.getState().canCompare).toBe(true);
    });
  });

  describe("removeFromSlot", () => {
    it("clears slot1", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      useComparisonStore.getState().addToSlot(mockEquipment2);

      useComparisonStore.getState().removeFromSlot(1);

      const state = useComparisonStore.getState();
      expect(state.slot1).toBeNull();
      expect(state.slot2).toEqual(mockEquipment2);
      expect(state.canCompare).toBe(false);
    });

    it("clears slot2", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      useComparisonStore.getState().addToSlot(mockEquipment2);

      useComparisonStore.getState().removeFromSlot(2);

      const state = useComparisonStore.getState();
      expect(state.slot1).toEqual(mockEquipment1);
      expect(state.slot2).toBeNull();
      expect(state.canCompare).toBe(false);
    });
  });

  describe("clearSlots", () => {
    it("resets everything", () => {
      useComparisonStore.getState().addToSlot(mockEquipment1);
      useComparisonStore.getState().addToSlot(mockEquipment2);

      useComparisonStore.getState().clearSlots();

      const state = useComparisonStore.getState();
      expect(state.slot1).toBeNull();
      expect(state.slot2).toBeNull();
      expect(state.canCompare).toBe(false);
    });
  });
});
