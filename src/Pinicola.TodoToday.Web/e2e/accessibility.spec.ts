import { test, expect } from '@playwright/test';
import AxeBuilder from '@axe-core/playwright';

test.describe('Todo Today Web Application Accessibility (a11y)', () => {
  test('should pass accessibility scan on initial load with active chart', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Work Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            itemCount: 1,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-1$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-1',
          name: 'Work Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Urgent Task',
                description: '',
                status: 'Active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
            ],
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.goto('/');

    const accessibilityScanResults = await new AxeBuilder({ page }).analyze();
    expect(accessibilityScanResults.violations).toEqual([]);
  });

  test('should pass accessibility scan during chart creation and item input state', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Work Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            itemCount: 0,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-1$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-1',
          name: 'Work Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          quadrants: {
            urgentImportant: [],
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.goto('/');

    // Open new chart input
    await page.click('#btn-new-chart');

    // Open quadrant add item input
    await page.click('#btn-add-item-urgentImportant');

    const accessibilityScanResults = await new AxeBuilder({ page }).analyze();
    expect(accessibilityScanResults.violations).toEqual([]);
  });
});
