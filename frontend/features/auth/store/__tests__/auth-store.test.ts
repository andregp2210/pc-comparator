import { describe, it, expect, beforeEach } from "vitest";
import { useAuthStore } from "../auth-store";
import { STORAGE_KEYS } from "@/shared/lib/constants";
import type { User } from "@/shared/types/api.types";

const mockUser: User = {
  id: 1,
  email: "admin@test.com",
  role: "Admin",
  name: "Admin User",
};

describe("useAuthStore", () => {
  beforeEach(() => {
    localStorage.clear();
    useAuthStore.setState({
      user: null,
      token: null,
      isAuthenticated: false,
      isLoading: true,
    });
  });

  describe("login", () => {
    it("sets user, token, and isAuthenticated", () => {
      useAuthStore.getState().login("test-token", mockUser);

      const state = useAuthStore.getState();
      expect(state.user).toEqual(mockUser);
      expect(state.token).toBe("test-token");
      expect(state.isAuthenticated).toBe(true);
    });

    it("persists token to localStorage", () => {
      useAuthStore.getState().login("test-token", mockUser);

      expect(localStorage.getItem(STORAGE_KEYS.TOKEN)).toBe("test-token");
    });

    it("persists user to localStorage as JSON", () => {
      useAuthStore.getState().login("test-token", mockUser);

      const stored = localStorage.getItem(STORAGE_KEYS.USER);
      expect(stored).toBe(JSON.stringify(mockUser));
    });
  });

  describe("logout", () => {
    it("clears state", () => {
      useAuthStore.getState().login("test-token", mockUser);
      useAuthStore.getState().logout();

      const state = useAuthStore.getState();
      expect(state.user).toBeNull();
      expect(state.token).toBeNull();
      expect(state.isAuthenticated).toBe(false);
    });

    it("clears localStorage", () => {
      useAuthStore.getState().login("test-token", mockUser);
      useAuthStore.getState().logout();

      expect(localStorage.getItem(STORAGE_KEYS.TOKEN)).toBeNull();
      expect(localStorage.getItem(STORAGE_KEYS.USER)).toBeNull();
    });
  });

  describe("loadFromStorage", () => {
    it("hydrates from valid localStorage data", () => {
      localStorage.setItem(STORAGE_KEYS.TOKEN, "stored-token");
      localStorage.setItem(STORAGE_KEYS.USER, JSON.stringify(mockUser));

      useAuthStore.getState().loadFromStorage();

      const state = useAuthStore.getState();
      expect(state.token).toBe("stored-token");
      expect(state.user).toEqual(mockUser);
      expect(state.isAuthenticated).toBe(true);
      expect(state.isLoading).toBe(false);
    });

    it("handles missing token gracefully", () => {
      useAuthStore.getState().loadFromStorage();

      const state = useAuthStore.getState();
      expect(state.isAuthenticated).toBe(false);
      expect(state.isLoading).toBe(false);
    });

    it("handles invalid JSON gracefully", () => {
      localStorage.setItem(STORAGE_KEYS.TOKEN, "token");
      localStorage.setItem(STORAGE_KEYS.USER, "not-valid-json");

      useAuthStore.getState().loadFromStorage();

      const state = useAuthStore.getState();
      expect(state.isAuthenticated).toBe(false);
      expect(state.isLoading).toBe(false);
      expect(localStorage.getItem(STORAGE_KEYS.TOKEN)).toBeNull();
      expect(localStorage.getItem(STORAGE_KEYS.USER)).toBeNull();
    });
  });
});
