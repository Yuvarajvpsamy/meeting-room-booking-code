import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './tests',
  // Several specs seed/clean up data with raw `sqlite3` CLI calls against the one shared
  // rooms.db file (the app itself is race-safe — see booking-create's design — but these
  // out-of-band CLI writes have no such protection against each other). Run serially to
  // avoid transient "database is locked" failures between spec files.
  fullyParallel: false,
  workers: 1,
  retries: 0,
  reporter: [['list']],
  use: {
    baseURL: 'http://127.0.0.1:4200',
    trace: 'on-first-retry',
  },
  projects: [
    { name: 'chromium', use: { ...devices['Desktop Chrome'] } },
  ],
  webServer: [
    {
      command: 'dotnet run --urls http://127.0.0.1:5298',
      cwd: '../backend',
      url: 'http://127.0.0.1:5298/openapi/v1.json',
      reuseExistingServer: !process.env.CI,
      timeout: 60_000,
    },
    {
      command: 'npx ng serve --port 4200 --host 127.0.0.1',
      cwd: '../frontend',
      url: 'http://127.0.0.1:4200',
      reuseExistingServer: !process.env.CI,
      timeout: 120_000,
    },
  ],
});
