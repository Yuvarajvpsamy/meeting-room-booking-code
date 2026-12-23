import { execSync } from 'node:child_process';
import path from 'node:path';
import { test, expect } from '@playwright/test';

const dbPath = path.resolve(__dirname, '../../backend/rooms.db');

function dayAfterTomorrowIso(): string {
  const d = new Date();
  d.setDate(d.getDate() + 2);
  return d.toISOString().slice(0, 10);
}

test.describe('booking-create', () => {
  const bookingDate = dayAfterTomorrowIso();

  test.afterAll(() => {
    // Clean up any booking this test created, so repeated runs start from a clean slate.
    execSync(`sqlite3 "${dbPath}" "DELETE FROM Bookings WHERE RoomId = 3 AND StartTime LIKE '${bookingDate}%'"`);
  });

  test('creates a booking, rejects an overlapping one, and rejects an invalid email', async ({ page }) => {
    await page.goto('/rooms');
    await page.getByRole('link', { name: /Lavender/ }).click();
    await expect(page.getByRole('heading', { name: 'Lavender' })).toBeVisible();

    await page.getByLabel('Your name').fill('Jane Doe');
    await page.getByLabel('Your email').fill('jane@example.com');
    await page.getByLabel('Purpose').fill('Team sync');
    await page.getByLabel('Booking date').fill(bookingDate);
    await page.getByLabel('Booking start time').fill('10:00');
    await page.getByLabel('Booking end time').fill('11:00');
    await page.getByRole('button', { name: 'Book room' }).click();

    await expect(page.getByText(/Booked!/)).toBeVisible();
    await expect(page.getByText('Team sync')).toBeVisible();

    await page.getByLabel('Your name').fill('John Smith');
    await page.getByLabel('Your email').fill('john@example.com');
    await page.getByLabel('Purpose').fill('Overlapping meeting');
    await page.getByLabel('Booking start time').fill('10:30');
    await page.getByLabel('Booking end time').fill('11:30');
    await page.getByRole('button', { name: 'Book room' }).click();

    await expect(page.getByText(/already booked/)).toBeVisible();

    await page.getByLabel('Your email').fill('not-an-email');
    await page.getByLabel('Booking start time').fill('14:00');
    await page.getByLabel('Booking end time').fill('15:00');
    await page.getByRole('button', { name: 'Book room' }).click();

    await expect(page.locator('.booking-error')).toHaveText('Requester email is not a valid email address.');
  });
});
