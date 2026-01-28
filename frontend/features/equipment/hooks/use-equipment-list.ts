import { useQuery } from '@tanstack/react-query';
import { equipmentService, type EquipmentFilters } from '../services/equipment.service';
import { QUERY_KEYS, CACHE_TIME } from '@/shared/lib/constants';

/**
 * Custom hook for fetching equipment list with filters
 * Handles loading, error states, and caching
 */
export function useEquipmentList(filters?: EquipmentFilters) {
  const query = useQuery({
    queryKey: [QUERY_KEYS.EQUIPMENT_LIST, filters],
    queryFn: () => equipmentService.getAll(filters),
    staleTime: CACHE_TIME.SHORT,
  });

  return {
    equipment: query.data?.data ?? [],
    pagination: query.data?.pagination,
    isLoading: query.isLoading,
    isError: query.isError,
    error: query.error,
    refetch: query.refetch,
  };
}
