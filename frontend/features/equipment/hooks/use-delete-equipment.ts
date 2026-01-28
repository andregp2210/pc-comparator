import { useMutation, useQueryClient } from '@tanstack/react-query';
import { equipmentService } from '../services/equipment.service';
import { QUERY_KEYS } from '@/shared/lib/constants';

/**
 * Custom hook for deleting equipment
 * Automatically invalidates related caches on success
 */
export function useDeleteEquipment() {
  const queryClient = useQueryClient();

  const mutation = useMutation({
    mutationFn: (id: number) => equipmentService.delete(id),
    onSuccess: (_, id) => {
      // Invalidate equipment list and specific equipment detail
      queryClient.invalidateQueries({ queryKey: [QUERY_KEYS.EQUIPMENT_LIST] });
      queryClient.invalidateQueries({
        queryKey: [QUERY_KEYS.EQUIPMENT_DETAIL, id],
      });
    },
  });

  return {
    deleteEquipment: mutation.mutate,
    deleteAsync: mutation.mutateAsync,
    isLoading: mutation.isPending,
    isError: mutation.isError,
    error: mutation.error,
    isSuccess: mutation.isSuccess,
  };
}
