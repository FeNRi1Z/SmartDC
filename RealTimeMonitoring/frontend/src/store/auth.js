import { defineStore } from 'pinia';
import api from '../api/axios';

import { ElMessage } from 'element-plus';

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: null,
    user: null,
    isRemember: false,
    loading: false,
    error: null,
  }),

  getters: {
    isAuthenticated: (state) => !!state.token,
  },

  actions: {
    loadFromStorage() {
      const savedToken = localStorage.getItem('token');
      const savedUser = localStorage.getItem('user');

      if (savedToken) this.token = savedToken;
      if (savedUser) this.user = JSON.parse(savedUser);
    },

    async login(email, password) {
      if (this.loading) return;

      this.loading = true;
      this.error = null;
      try {
        const res = await api.post('/Auth/login', { email, password });
        const { token, id, username } = res.data.data;

        this.token = token;
        this.user = { id, username };

        if (this.isRemember) {
          localStorage.setItem('token', token);
          localStorage.setItem('user', JSON.stringify({ id, username }));
        }

        ElMessage({
          message: `Welcome back, ${this.user.username || 'User'} 👋`,
          type: 'success',
          duration: 1000,
        });

        return true;
      } catch (err) {
        this.error = err.response?.data?.message || 'Login failed.';

        ElMessage({
          message: this.error,
          type: 'error',
          duration: 1000,
        });

        return false;
      } finally {
        this.loading = false;
      }
    },

    async logout() {
      if (this.loading) return false;
      this.loading = true;

      this.user = null;
      this.token = null;
      localStorage.removeItem('token');
      localStorage.removeItem('user');

      if (!this.isAuthenticated) {
        ElMessage({
          message: 'You have logged out.',
          type: 'success',
          duration: 2000,
        });
        this.loading = false;
        return true;
      } else {
        ElMessage({
          message: 'Log out failed.',
          type: 'error',
          duration: 2000,
        });
        this.loading = false;
        return false;
      }
    },
  },
});
