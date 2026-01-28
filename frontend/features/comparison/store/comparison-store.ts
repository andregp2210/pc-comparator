import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { Equipment } from '@/shared/types/api.types';

type ComparisonState = {
  slot1: Equipment | null;
  slot2: Equipment | null;
  addToSlot: (equipment: Equipment) => void;
  removeFromSlot: (slot: 1 | 2) => void;
  clearSlots: () => void;
  canCompare: boolean;
};

export const useComparisonStore = create<ComparisonState>()(
  persist(
    (set, get) => ({
      slot1: null,
      slot2: null,
      canCompare: false,

      addToSlot: (equipment: Equipment) => {
        const { slot1, slot2 } = get();

        // If equipment already in a slot, do nothing
        if (slot1?.id === equipment.id || slot2?.id === equipment.id) {
          return;
        }

        // Fill first available slot
        if (!slot1) {
          set({ slot1: equipment, canCompare: !!slot2 });
        } else if (!slot2) {
          set({ slot2: equipment, canCompare: true });
        } else {
          // Both slots filled, replace slot1
          set({ slot1: equipment });
        }
      },

      removeFromSlot: (slot: 1 | 2) => {
        if (slot === 1) {
          set((state) => ({ slot1: null, canCompare: false }));
        } else {
          set((state) => ({ slot2: null, canCompare: false }));
        }
      },

      clearSlots: () => {
        set({ slot1: null, slot2: null, canCompare: false });
      },
    }),
    {
      name: 'comparison-slots',
    }
  )
);
