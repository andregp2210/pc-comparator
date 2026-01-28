'use client';

import { Equipment } from '@/shared/types/api.types';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { useRouter } from 'next/navigation';

export interface ComparisonSlotsProps {
  slot1: Equipment | null;
  slot2: Equipment | null;
  onRemoveSlot: (slot: 1 | 2) => void;
  onClear: () => void;
  canCompare: boolean;
}

export function ComparisonSlots({
  slot1,
  slot2,
  onRemoveSlot,
  onClear,
  canCompare,
}: ComparisonSlotsProps) {
  const router = useRouter();

  function handleCompare() {
    if (canCompare) {
      window.scrollTo({ top: 0, behavior: 'smooth' });
      router.push('/compare');
    }
  }

  if (!slot1 && !slot2) {
    return null;
  }

  return (
    <div className="fixed bottom-0 left-0 right-0 bg-white border-t-2 border-blue-200 shadow-2xl z-50">
      <div className="max-w-7xl mx-auto px-3 sm:px-6 lg:px-8 py-3 sm:py-4">
        {/* Desktop Layout */}
        <div className="hidden md:flex items-center justify-between gap-4">
          {/* Slots */}
          <div className="flex gap-4 flex-1">
            {/* Slot 1 */}
            <div className="flex-1">
              {slot1 ? (
                <div className="flex items-center justify-between bg-blue-50 border-2 border-blue-300 rounded-lg px-4 py-3 shadow-sm">
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-semibold text-gray-900 truncate">
                      {slot1.ramValue} {slot1.ramUnit} RAM | {slot1.storageValue} {slot1.storageUnit} {slot1.storageType}
                    </p>
                    <p className="text-xs text-gray-600 truncate">
                      {slot1.processorName}
                    </p>
                  </div>
                  <Button
                    variant="ghost"
                    size="sm"
                    onClick={() => onRemoveSlot(1)}
                    className="ml-2 hover:bg-blue-100"
                  >
                    ×
                  </Button>
                </div>
              ) : (
                <div className="flex items-center justify-center bg-gray-50 border-2 border-dashed border-gray-300 rounded-lg px-4 py-3">
                  <p className="text-sm text-gray-500 font-medium">Select first PC</p>
                </div>
              )}
            </div>

            {/* VS Badge */}
            <div className="flex items-center">
              <Badge variant="secondary" className="text-sm font-bold px-3 py-1">
                VS
              </Badge>
            </div>

            {/* Slot 2 */}
            <div className="flex-1">
              {slot2 ? (
                <div className="flex items-center justify-between bg-emerald-50 border-2 border-emerald-300 rounded-lg px-4 py-3 shadow-sm">
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-semibold text-gray-900 truncate">
                      {slot2.ramValue} {slot2.ramUnit} RAM | {slot2.storageValue} {slot2.storageUnit} {slot2.storageType}
                    </p>
                    <p className="text-xs text-gray-600 truncate">
                      {slot2.processorName}
                    </p>
                  </div>
                  <Button
                    variant="ghost"
                    size="sm"
                    onClick={() => onRemoveSlot(2)}
                    className="ml-2 hover:bg-emerald-100"
                  >
                    ×
                  </Button>
                </div>
              ) : (
                <div className="flex items-center justify-center bg-gray-50 border-2 border-dashed border-gray-300 rounded-lg px-4 py-3">
                  <p className="text-sm text-gray-500 font-medium">Select second PC</p>
                </div>
              )}
            </div>
          </div>

          {/* Actions */}
          <div className="flex gap-2">
            <Button variant="ghost" size="sm" onClick={onClear} className="font-semibold">
              Clear
            </Button>
            <Button
              onClick={handleCompare}
              disabled={!canCompare}
              size="sm"
              className="bg-gradient-to-r from-blue-600 to-indigo-600 hover:from-blue-700 hover:to-indigo-700 text-white font-semibold shadow-lg"
            >
              Compare
            </Button>
          </div>
        </div>

        {/* Mobile Layout */}
        <div className="md:hidden space-y-2">
          <div className="flex items-center justify-between mb-2">
            <p className="text-xs font-bold text-blue-900">Compare PCs</p>
            <div className="flex gap-1">
              <Button variant="ghost" size="sm" onClick={onClear} className="text-xs h-7 px-2">
                Clear
              </Button>
              <Button
                onClick={handleCompare}
                disabled={!canCompare}
                size="sm"
                className="bg-gradient-to-r from-blue-600 to-indigo-600 hover:from-blue-700 hover:to-indigo-700 text-white font-semibold text-xs h-7 px-3"
              >
                Compare
              </Button>
            </div>
          </div>

          {/* Slot 1 Mobile */}
          {slot1 ? (
            <div className="flex items-center justify-between bg-blue-50 border-2 border-blue-300 rounded-lg px-3 py-2">
              <div className="flex-1 min-w-0">
                <p className="text-xs font-bold text-blue-700">PC 1</p>
                <p className="text-xs font-medium text-gray-900 truncate">
                  {slot1.ramValue}{slot1.ramUnit} | {slot1.storageValue}{slot1.storageUnit}
                </p>
              </div>
              <Button
                variant="ghost"
                size="sm"
                onClick={() => onRemoveSlot(1)}
                className="ml-2 h-7 w-7 p-0 hover:bg-blue-100"
              >
                ×
              </Button>
            </div>
          ) : (
            <div className="flex items-center justify-center bg-gray-50 border-2 border-dashed border-gray-300 rounded-lg px-3 py-2">
              <p className="text-xs text-gray-500 font-medium">Select PC 1</p>
            </div>
          )}

          {/* Slot 2 Mobile */}
          {slot2 ? (
            <div className="flex items-center justify-between bg-emerald-50 border-2 border-emerald-300 rounded-lg px-3 py-2">
              <div className="flex-1 min-w-0">
                <p className="text-xs font-bold text-emerald-700">PC 2</p>
                <p className="text-xs font-medium text-gray-900 truncate">
                  {slot2.ramValue}{slot2.ramUnit} | {slot2.storageValue}{slot2.storageUnit}
                </p>
              </div>
              <Button
                variant="ghost"
                size="sm"
                onClick={() => onRemoveSlot(2)}
                className="ml-2 h-7 w-7 p-0 hover:bg-emerald-100"
              >
                ×
              </Button>
            </div>
          ) : (
            <div className="flex items-center justify-center bg-gray-50 border-2 border-dashed border-gray-300 rounded-lg px-3 py-2">
              <p className="text-xs text-gray-500 font-medium">Select PC 2</p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
