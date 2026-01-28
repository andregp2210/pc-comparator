import { apiClient } from '@/shared/lib/api-client';
import { ApiResponse, LoginRequest, LoginResponse } from '@/shared/types/api.types';

export const authService = {
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    const response = await apiClient.post<ApiResponse<LoginResponse>>(
      '/auth/login',
      credentials
    );
    return response.data.data!;
  },
};
