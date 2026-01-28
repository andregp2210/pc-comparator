import { useMutation } from '@tanstack/react-query';
import { useRouter } from 'next/navigation';
import { authService } from '../services/auth.service';
import { useAuthStore } from '../store/auth-store';
import { LoginRequest } from '@/shared/types/api.types';
import { ROUTES } from '@/shared/lib/constants';

/**
 * Custom hook for login mutation
 * Handles login logic, token storage, and navigation
 */
export function useLogin() {
  const router = useRouter();
  const { login: setAuth } = useAuthStore();

  const mutation = useMutation({
    mutationFn: (credentials: LoginRequest) => authService.login(credentials),
    onSuccess: (data) => {
      // Store auth data in Zustand + localStorage
      setAuth(data.token, data.user);

      // Navigate to equipment page
      router.push(ROUTES.EQUIPMENT);
    },
  });

  return {
    login: mutation.mutate,
    isLoading: mutation.isPending,
    error: mutation.error,
    isError: mutation.isError,
    isSuccess: mutation.isSuccess,
  };
}
