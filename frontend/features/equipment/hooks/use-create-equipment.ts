import { useMutation, useQueryClient } from '@tanstack/react-query';
import { equipmentService } from '../services/equipment.service';
import { CreateEquipmentRequest } from '@/shared/types/api.types';
import { QUERY_KEYS } from '@/shared/lib/constants';

/**
 * Custom hook for creating equipment
 * Automatically invalidates equipment list cache on success
 */
export function useCreateEquipment() {
  const queryClient = useQueryClient();

  const mutation = useMutation({
    mutationFn: (data: CreateEquipmentRequest) => equipmentService.create(data),
    onSuccess: () => {
      // Invalidate equipment list to refetch with new data
      queryClient.invalidateQueries({ queryKey: [QUERY_KEYS.EQUIPMENT_LIST] });
    },
  });

  return {
    create: mutation.mutate,
    createAsync: mutation.mutateAsync,
    isLoading: mutation.isPending,
    isError: mutation.isError,
    error: mutation.error,
    isSuccess: mutation.isSuccess,
    data: mutation.data,
  };
}
