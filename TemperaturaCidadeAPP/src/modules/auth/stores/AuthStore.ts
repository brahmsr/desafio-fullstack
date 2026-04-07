import { defineStore } from "pinia";
import { AuthService } from "../services/AuthServices";
import { useRouter } from 'vue-router';

interface User {
    email: string;
    token: string;
}

export const useAuthStore = defineStore("auth", {
    state: () => ({
        user: null as User | null,
        token: localStorage.getItem('token') || null,
        isLoading: false
    }),

    actions: {
        async register(email: string, password: string) {
            this.isLoading = true;

            try {
                const response = await AuthService.register({ email, password });

                this.user = {
                    email: response.email,
                    token: response.token
                };
                this.token = response.token;

            } catch (error) {
                console.error("Error registering user:", error);
            } finally {
                this.isLoading = false;
            }
        },
  

    async login(email: string, password: string) {
        this.isLoading = true;

        try {
            const response = await AuthService.login({ email, password });

            this.user = {
                    email: response.email,
                    token: response.token
            };
            this.token = response.token;

            localStorage.setItem("token", response.token);
        } finally {
            this.isLoading = false;
        }
    },

    logout() {
        this.user = null;
        this.token = null;
        localStorage.removeItem("token");
    }
}
});