// Generic API Response wrapper
export type ApiResponse<T> =
  | {
      success: true;
      data: T;
      error: null;
      meta: {
        timestamp: string;
      };
    }
  | {
      success: false;
      data: null;
      error: ApiError;
      meta: {
        timestamp: string;
      };
    };

// API Error structure
export type ApiError = {
  code: string;
  message: string;
  details?: Array<{ field: string; message: string }>;
};

// Paginated Response
export type PagedResponse<T> = {
  success: true;
  data: T[];
  pagination: {
    page: number;
    pageSize: number;
    totalItems: number;
    totalPages: number;
    hasNextPage: boolean;
    hasPreviousPage: boolean;
  };
  meta: {
    timestamp: string;
  };
};

// Authentication types
export type LoginRequest = {
  email: string;
  password: string;
};

export type LoginResponse = {
  token: string;
  user: User;
  expiresAt: string;
};

export type User = {
  id: number;
  email: string;
  role: "Admin" | "User";
  name: string;
};

// Equipment types
export type Equipment = {
  id: number;
  ramValue: number;
  ramUnit: string;
  storageValue: number;
  storageUnit: string;
  storageType: string;
  usb2Count: number;
  usb3Count: number;
  usbCCount: number;
  weightValue: number;
  weightUnit: string;
  psuWatts: number;
  processorName: string;
  graphicsCardName: string;
  ramInGB: number;
  storageInGB: number;
  weightInKg: number;
  weightDisplay: string;
  performanceScore?: number;
  createdAt: string;
  updatedAt: string;
};

export type CreateEquipmentRequest = {
  ramValue: number;
  ramUnit: string;
  storageValue: number;
  storageUnit: string;
  storageType: string;
  usb2Count: number;
  usb3Count: number;
  usbCCount: number;
  weightValue: number;
  weightUnit: string;
  psuWatts: number;
  processorName: string;
  graphicsCardName: string;
};

export type UpdateEquipmentRequest = CreateEquipmentRequest;

// Comparison types
export type ComparisonRequest = {
  equipment1Id: number;
  equipment2Id: number;
};

export type ComparisonResponse = {
  equipment1Id: number;
  equipment2Id: number;
  breakdown: ComparisonBreakdown;
  overallScores: {
    equipment1: number;
    equipment2: number;
  };
  winner: number;
  recommendation: string;
};

export type ComparisonBreakdown = {
  ram: CategoryScore;
  storage: CategoryScore;
  weight: CategoryScore;
  usbPorts: CategoryScore;
  psu: CategoryScore;
};

export type CategoryScore = {
  equipment1Score: number;
  equipment2Score: number;
  winner: number;
  difference: string;
};
