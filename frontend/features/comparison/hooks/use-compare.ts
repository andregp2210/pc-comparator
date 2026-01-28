import { useMutation } from '@tanstack/react-query';
import { comparisonService } from '../services/comparison.service';
import { ComparisonRequest } from '@/shared/types/api.types';

/**
 * Custom hook for comparing two equipment
 * Handles comparison logic and state
 */
export function useCompare() {
  const mutation = useMutation({
    mutationFn: (request: ComparisonRequest) => comparisonService.compare(request),
  });

  return {
    compare: mutation.mutate,
    compareAsync: mutation.mutateAsync,
    result: mutation.data,
    isLoading: mutation.isPending,
    isError: mutation.isError,
    error: mutation.error,
    isSuccess: mutation.isSuccess,
    reset: mutation.reset,
  };
}
