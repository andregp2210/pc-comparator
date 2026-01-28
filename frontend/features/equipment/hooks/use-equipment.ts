import { useQuery } from '@tanstack/react-query';
import { equipmentService } from '../services/equipment.service';
import { QUERY_KEYS, CACHE_TIME } from '@/shared/lib/constants';

/**
 * Custom hook for fetching single equipment by ID
 * Handles loading, error states, and caching
 */
export function useEquipment(id: number) {
  const query = useQuery({
    queryKey: [QUERY_KEYS.EQUIPMENT_DETAIL, id],
    queryFn: () => equipmentService.getById(id),
    staleTime: CACHE_TIME.MEDIUM,
    enabled: !!id,
  });

  return {
    equipment: query.data,
    isLoading: query.isLoading,
    isError: query.isError,
    error: query.error,
  };
}
