// src/store/auth.js
import { defineStore } from 'pinia';
import api from '../api/axios';

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: null,
    user: null,
    loading: false,
    isRemember: false,
    error: null,
  }),

  getters: {
    isAuthenticated: (state) => !!state.token,
  },

  actions: {
    /**
     * โหลดข้อมูล token และ user จาก localStorage
     * เรียกทันทีตอนเริ่ม app (ใน main.js)
     */
    loadFromStorage() {
      const savedToken = localStorage.getItem('token');
      const savedUser = localStorage.getItem('user');

      if (savedToken) this.token = savedToken;
      if (savedUser) this.user = JSON.parse(savedUser);
    },

    /**
     * Login และบันทึก token + user ลง localStorage
     */
    async login(email, password) {
      this.loading = true;
      this.error = null;
      try {
        const res = await api.post('/Auth/Login', { email, password });
        // สมมติ backend ส่งข้อมูลแบบนี้กลับมา
        // { data: { token, id, username } }

        const { token, id, username } = res.data.data;

        this.token = token;
        this.user = { id, username };

        if (this.isRemember) {
          localStorage.setItem('token', token);
          localStorage.setItem('user', JSON.stringify({ id, username }));
        }

        return true;
      } catch (err) {
        this.error = err.response?.data?.message || 'Login failed';
        return false;
      } finally {
        this.loading = false;
      }
    },

    /**
     * Logout แบบปลอดภัย
     */
    logout() {
      this.token = null;
      this.user = null;
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    },
  },
});
