import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [vue()],
  server: {
    host: true, // ทำให้ Vite รับการเชื่อมต่อจากภายนอก container
    port: 5173, // ตรวจสอบให้แน่ใจว่า port ตรงกับใน docker-compose.yml
    watch: {
      // --- บรรทัดสำคัญอยู่ตรงนี้ ---
      usePolling: true, // บังคับให้ Vite ตรวจสอบไฟล์ตลอดเวลา
    },
  },
})