import { execSync } from 'node:child_process';
import path from 'node:path';
import { test, expect } from '@playwright/test';

const dbPath = path.resolve(__dirname, '../../backend/rooms.db');

function tomorrowIso(): string {
  const d = new Date();
  d.setDate(d.getDate() + 1);
  return d.toISOString().slice(0, 10);
}

test.describe('room-availability', () => {
  const bookingDate = tomorrowIso();

  // EF Core's SQLite provider stores DateTime as TEXT in "yyyy-MM-dd HH:mm:ss.fffffff" and
  // compares it lexicographically, so seed data must match that exact format or the
  // overlap query silently fails to match.
  const seededStart = `${bookingDate} 09:00:00.0000000`;
  const seededEnd = `${bookingDate} 10:00:00.0000000`;

  test.beforeAll(() => {
    execSync(
      `sqlite3 "${dbPath}" "INSERT INTO Bookings (RoomId, StartTime, EndTime) VALUES (1, '${seededStart}', '${seededEnd}')"`,
    );
  });

  test.afterAll(() => {
    execSync(`sqlite3 "${dbPath}" "DELETE FROM Bookings WHERE RoomId = 1 AND StartTime = '${seededStart}'"`);
  });

  test('reports a conflicting window as unavailable and a non-overlapping window as available', async ({ page }) => {
    await page.goto('/rooms');
    await page.getByRole('link', { name: /Orchid/ }).click();
    await expect(page.getByRole('heading', { name: 'Orchid' })).toBeVisible();

    await page.getByLabel('Date', { exact: true }).fill(bookingDate);
    await page.getByLabel('Start time', { exact: true }).fill('09:30');
    await page.getByLabel('End time', { exact: true }).fill('10:30');
    await page.getByRole('button', { name: 'Check availability' }).click();

    await expect(page.getByText(/Not available/)).toBeVisible();
    await expect(page.getByText(/conflicts with a booking/)).toBeVisible();

    await page.getByLabel('Start time', { exact: true }).fill('11:00');
    await page.getByLabel('End time', { exact: true }).fill('12:00');
    await page.getByRole('button', { name: 'Check availability' }).click();

    await expect(page.getByText('This room is available for the selected time.')).toBeVisible();
  });
});
