import { defineConfig } from '@playwright/test'

export default defineConfig({
  testDir: './tests',
  use: {
    baseURL: 'http://localhost:5173',
    trace: 'on-first-retry',
  },
  webServer: [
    {
      command: 'dotnet run --project ../../src/RouteBridge.Api -- --environment Demo',
      url: 'http://localhost:5042/health',
      reuseExistingServer: true,
    },
    {
      command: 'npm run dev --prefix ../../src/RouteBridge.Web',
      url: 'http://localhost:5173',
      reuseExistingServer: true,
    },
  ],
})
