import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  server: {
    host: true,
    port: 5173,
    allowedHosts: ['frontend.realtimemonitoring.orb.local'],
    watch: {
      usePolling: true,
      interval: 150,
    },
  },
});
