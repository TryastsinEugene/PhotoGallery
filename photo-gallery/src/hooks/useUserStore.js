import { create } from "zustand"
import { persist } from "zustand/middleware";

export const useUserStore = create(persist(
    (set) => ({
    userId: null,
    setUserId: (id) => set({ userId: id}),
    clearUser: () => set({ userId: null})
})))