import { test, expect } from '@playwright/test';

test.describe('room-catalog', () => {
  test('list renders 5 rooms, filters by location and capacity, and opens a room detail view', async ({ page }) => {
    await page.goto('/rooms');

    const roomItems = page.locator('.rooms li');
    await expect(roomItems).toHaveCount(5);
    await expect(page.getByText('Orchid')).toBeVisible();
    await expect(page.getByText('Tulip')).toBeVisible();

    await page.getByLabel('Location').fill('Floor 1');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(roomItems).toHaveCount(2);
    await expect(page.getByText('Orchid')).toBeVisible();
    await expect(page.getByText('Jasmine')).toBeVisible();
    await expect(page.getByText('Lavender')).not.toBeVisible();

    await page.getByLabel('Location').fill('');
    await page.getByLabel('Minimum capacity').fill('10');
    await page.getByRole('button', { name: 'Search' }).click();
    await expect(roomItems).toHaveCount(2);
    await expect(page.getByText('Lotus')).toBeVisible();
    await expect(page.getByText('Tulip')).toBeVisible();

    await page.getByRole('link', { name: /Lotus/ }).click();
    await expect(page.getByRole('heading', { name: 'Lotus' })).toBeVisible();
    await expect(page.getByText('Floor 2')).toBeVisible();
    await expect(page.getByText('Whiteboard, Video Conferencing, Display')).toBeVisible();
  });
});
