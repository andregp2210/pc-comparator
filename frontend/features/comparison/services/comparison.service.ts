import { apiClient } from '@/shared/lib/api-client';
import { ApiResponse, ComparisonRequest, ComparisonResponse } from '@/shared/types/api.types';

export const comparisonService = {
  async compare(request: ComparisonRequest): Promise<ComparisonResponse> {
    const response = await apiClient.post<ApiResponse<ComparisonResponse>>(
      '/comparison/compare',
      request
    );
    return response.data.data!;
  },
};
