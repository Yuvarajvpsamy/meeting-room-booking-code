import { execSync } from 'node:child_process';
import path from 'node:path';
import { test, expect } from '@playwright/test';

const dbPath = path.resolve(__dirname, '../../backend/rooms.db');

function threeDaysFromNowIso(): string {
  const d = new Date();
  d.setDate(d.getDate() + 3);
  return d.toISOString().slice(0, 10);
}

test.describe('booking-management', () => {
  const bookingDate = threeDaysFromNowIso();
  const email = 'mybookings-e2e@example.com';

  test.afterAll(() => {
    // Safety net in case an assertion fails mid-test and the booking is never cancelled.
    execSync(`sqlite3 "${dbPath}" "DELETE FROM Bookings WHERE RequesterEmail = '${email}'"`);
  });

  test('shows a created booking in My Bookings and removes it after cancellation', async ({ page }) => {
    await page.goto('/rooms');
    await page.getByRole('link', { name: /Jasmine/ }).click();
    await expect(page.getByRole('heading', { name: 'Jasmine' })).toBeVisible();

    await page.getByLabel('Your name').fill('My Bookings Tester');
    await page.getByLabel('Your email').fill(email);
    await page.getByLabel('Purpose').fill('e2e booking-management check');
    await page.getByLabel('Booking date').fill(bookingDate);
    await page.getByLabel('Booking start time').fill('09:00');
    await page.getByLabel('Booking end time').fill('10:00');
    await page.getByRole('button', { name: 'Book room' }).click();
    await expect(page.getByText(/Booked!/)).toBeVisible();

    await page.goto('/my-bookings');
    await page.getByLabel('Your email').fill(email);
    await page.getByRole('button', { name: 'Show my bookings' }).click();

    await expect(page.getByText('Jasmine')).toBeVisible();
    await expect(page.getByText('e2e booking-management check')).toBeVisible();

    await page.getByRole('button', { name: 'Cancel' }).click();
    await expect(page.getByText('Cancel this booking?')).toBeVisible();
    await page.getByRole('button', { name: 'Yes, cancel' }).click();

    await expect(page.getByText('e2e booking-management check')).not.toBeVisible();
    await expect(page.getByText('You have no bookings.')).toBeVisible();
  });
});
