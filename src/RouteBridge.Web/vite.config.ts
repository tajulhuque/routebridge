import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vitest/config'

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5042',
      '/health': 'http://localhost:5042',
    },
  },
  test: {
    environment: 'jsdom',
    globals: true,
  },
})
