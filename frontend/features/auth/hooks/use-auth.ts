import { useEffect } from 'react';
import { useAuthStore } from '../store/auth-store';

/**
 * Custom hook for accessing authentication state
 * Loads auth state from localStorage on mount
 */
export function useAuth() {
  const { user, token, isAuthenticated, isLoading, login, logout, loadFromStorage } = useAuthStore();

  useEffect(() => {
    loadFromStorage();
  }, [loadFromStorage]);

  return {
    user,
    token,
    isAuthenticated,
    isLoading,
    login,
    logout,
    isAdmin: user?.role === 'Admin',
    isUser: user?.role === 'User',
  };
}
