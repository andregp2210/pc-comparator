export const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5157/api/v1';

export const STORAGE_KEYS = {
  TOKEN: 'token',
  USER: 'user',
} as const;

export const ROUTES = {
  HOME: '/',
  LOGIN: '/login',
  EQUIPMENT: '/equipment',
  EQUIPMENT_DETAIL: (id: number | string) => `/equipment/${id}`,
  COMPARE: '/compare',
} as const;

export const QUERY_KEYS = {
  EQUIPMENT_LIST: 'equipment-list',
  EQUIPMENT_DETAIL: 'equipment-detail',
  COMPARISON: 'comparison',
} as const;

export const CACHE_TIME = {
  SHORT: 1000 * 60, // 1 minute
  MEDIUM: 1000 * 60 * 5, // 5 minutes
  LONG: 1000 * 60 * 30, // 30 minutes
} as const;
