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
            isReadOnly: false, itemCount: 1,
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
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Urgent Task',
                description: '',
                status: 'active',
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
            isReadOnly: false, itemCount: 0,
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
          isReadOnly: false, quadrants: {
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

  test('should pass accessibility scan for all todo item statuses (Active, Done, Postponed, Cancelled)', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Status Test Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 4,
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
          name: 'Status Test Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Active Task',
                description: '',
                status: 'active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-2',
                title: 'Done Task',
                description: '',
                status: 'done',
                sortOrder: 1,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-3',
                title: 'Postponed Task',
                description: '',
                status: 'postponed',
                sortOrder: 2,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-4',
                title: 'Cancelled Task',
                description: '',
                status: 'cancelled',
                sortOrder: 3,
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

  test('should pass accessibility scan when task review modal is open', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Review A11y Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false,
            itemCount: 2,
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
          name: 'Review A11y Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false,
          quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'First Task',
                description: '',
                status: 'active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-2',
                title: 'Second Task',
                description: '',
                status: 'active',
                sortOrder: 1,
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
    await page.click('#btn-review-tasks');
    await expect(page.locator('#task-review-modal')).toBeVisible();

    const accessibilityScanResults = await new AxeBuilder({ page }).analyze();
    expect(accessibilityScanResults.violations).toEqual([]);

    // Switch to quadrant review mode and verify accessibility
    await page.click('#btn-review-mode-quadrant');
    const quadrantScanResults = await new AxeBuilder({ page }).analyze();
    expect(quadrantScanResults.violations).toEqual([]);

    // Switch to sort review mode and verify accessibility
    await page.click('#btn-review-mode-sort');
    const sortScanResults = await new AxeBuilder({ page }).analyze();
    expect(sortScanResults.violations).toEqual([]);
  });
});
