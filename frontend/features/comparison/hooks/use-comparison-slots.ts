import { useComparisonStore } from '../store/comparison-store';

/**
 * Custom hook for accessing comparison slots
 * Provides easy access to slot state and actions
 */
export function useComparisonSlots() {
  const { slot1, slot2, canCompare, addToSlot, removeFromSlot, clearSlots } =
    useComparisonStore();

  return {
    slot1,
    slot2,
    canCompare,
    addToSlot,
    removeFromSlot,
    clearSlots,
    slotsCount: (slot1 ? 1 : 0) + (slot2 ? 1 : 0),
  };
}
