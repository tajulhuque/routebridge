import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vitest/config'

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'https://localhost:7042',
    },
  },
  test: {
    environment: 'jsdom',
    globals: true,
  },
})
