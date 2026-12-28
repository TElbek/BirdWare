import { defineStore } from 'pinia'
import axios, { HttpStatusCode } from 'axios'

type AuthStatus =
    | 'unknown'
    | 'authenticated'
    | 'unauthenticated'

export const useAuthenticateStore = defineStore('auth', {
    state: () => ({
        status: 'unknown' as AuthStatus,
    }),

    getters: {
        isAuthenticated: (state) =>
            state.status === 'authenticated',

        isInitialized: (state) =>
            state.status !== 'unknown'
    },

    actions: {
        async checkAuth() {
            try {
                const response = await axios.get(import.meta.env.VITE_VUE_API_BASE_URL + 'auth/me', { withCredentials: true });
                if(response.status === HttpStatusCode.Ok) {
                    this.setAuthenticated();
                }                
            } catch (error) {
                if (axios.isAxiosError(error) && (error.response?.status === 401 || error.response?.status === 304)) {
                    this.clearAuth()
                } else {
                    this.status = 'unknown'
                }
            }
        },

        setAuthenticated() {            
            this.status = 'authenticated'
        },

        clearAuth() {
            this.status = 'unauthenticated'
        }
    }
});