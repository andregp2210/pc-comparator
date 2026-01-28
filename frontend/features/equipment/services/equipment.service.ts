import { apiClient } from '@/shared/lib/api-client';
import {
  ApiResponse,
  PagedResponse,
  Equipment,
  CreateEquipmentRequest,
  UpdateEquipmentRequest,
} from '@/shared/types/api.types';

export type EquipmentFilters = {
  page?: number;
  pageSize?: number;
  minRAM?: number;
  maxRAM?: number;
  storageType?: string;
  minWeight?: number;
  maxWeight?: number;
  sortBy?: string;
  sortOrder?: 'asc' | 'desc';
};

export const equipmentService = {
  async getAll(filters?: EquipmentFilters): Promise<PagedResponse<Equipment>> {
    const params = new URLSearchParams();

    if (filters) {
      Object.entries(filters).forEach(([key, value]) => {
        if (value !== undefined && value !== null) {
          params.append(key, String(value));
        }
      });
    }

    const response = await apiClient.get<PagedResponse<Equipment>>(
      `/equipment?${params.toString()}`
    );
    return response.data;
  },

  async getById(id: number): Promise<Equipment> {
    const response = await apiClient.get<ApiResponse<Equipment>>(`/equipment/${id}`);
    return response.data.data!;
  },

  async create(data: CreateEquipmentRequest): Promise<Equipment> {
    const response = await apiClient.post<ApiResponse<Equipment>>('/equipment', data);
    return response.data.data!;
  },

  async update(id: number, data: UpdateEquipmentRequest): Promise<Equipment> {
    const response = await apiClient.put<ApiResponse<Equipment>>(
      `/equipment/${id}`,
      data
    );
    return response.data.data!;
  },

  async delete(id: number): Promise<void> {
    await apiClient.delete(`/equipment/${id}`);
  },
};
