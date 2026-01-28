import { useMutation, useQueryClient } from '@tanstack/react-query';
import { equipmentService } from '../services/equipment.service';
import { UpdateEquipmentRequest } from '@/shared/types/api.types';
import { QUERY_KEYS } from '@/shared/lib/constants';

/**
 * Custom hook for updating equipment
 * Automatically invalidates related caches on success
 */
export function useUpdateEquipment() {
  const queryClient = useQueryClient();

  const mutation = useMutation({
    mutationFn: ({ id, data }: { id: number; data: UpdateEquipmentRequest }) =>
      equipmentService.update(id, data),
    onSuccess: (_, variables) => {
      // Invalidate equipment list and specific equipment detail
      queryClient.invalidateQueries({ queryKey: [QUERY_KEYS.EQUIPMENT_LIST] });
      queryClient.invalidateQueries({
        queryKey: [QUERY_KEYS.EQUIPMENT_DETAIL, variables.id],
      });
    },
  });

  return {
    update: mutation.mutate,
    updateAsync: mutation.mutateAsync,
    isLoading: mutation.isPending,
    isError: mutation.isError,
    error: mutation.error,
    isSuccess: mutation.isSuccess,
  };
}
