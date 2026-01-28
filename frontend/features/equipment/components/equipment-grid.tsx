import { Equipment } from '@/shared/types/api.types';
import { EquipmentCard } from './equipment-card';

export interface EquipmentGridProps {
  equipment: Equipment[];
  onAddToComparison?: (equipment: Equipment) => void;
  comparisonIds?: number[];
}

export function EquipmentGrid({
  equipment,
  onAddToComparison,
  comparisonIds = [],
}: EquipmentGridProps) {
  if (equipment.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center py-16 text-center">
        <svg
          className="h-16 w-16 text-gray-400 mb-4"
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth={1.5}
            d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"
          />
        </svg>
        <p className="text-lg font-medium text-gray-900">No equipment found</p>
        <p className="text-sm text-gray-500 mt-1">
          Try adjusting your filters
        </p>
      </div>
    );
  }

  return (
    <div className="grid grid-cols-1 gap-8 sm:grid-cols-2 lg:grid-cols-2 xl:grid-cols-3 2xl:grid-cols-3">
      {equipment.map((item) => (
        <EquipmentCard
          key={item.id}
          equipment={item}
          onAddToComparison={onAddToComparison}
          isInComparison={comparisonIds.includes(item.id)}
        />
      ))}
    </div>
  );
}
