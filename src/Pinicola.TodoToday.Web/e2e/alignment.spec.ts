import { test, expect } from '@playwright/test';

test.describe('Todo Today Layout Alignment', () => {
  test('checkbox of a checked task is vertically aligned with an unchecked task', async ({ page }) => {
    // Mock the chart list API
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-alignment',
            name: 'Alignment Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 2,
          },
        ]),
      });
    });

    // Mock the specific chart API to return one Active and one Done task
    await page.route(/\/api\/charts\/chart-alignment$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-alignment',
          name: 'Alignment Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'task-active',
                title: 'Unchecked Task',
                description: '',
                status: 'Active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'task-done',
                title: 'Checked Task',
                description: '',
                status: 'Done',
                sortOrder: 1,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              }
            ],
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    // Navigate to the app
    await page.goto('/');

    // Wait for tasks to render
    const activeTaskCheckbox = page.locator('.todo-card.status-active .check-btn').first();
    const doneTaskCheckbox = page.locator('.todo-card.status-done .check-btn').first();

    await expect(activeTaskCheckbox).toBeVisible();
    await expect(doneTaskCheckbox).toBeVisible();

    // Get exact bounding boxes
    const activeBox = await activeTaskCheckbox.boundingBox();
    const doneBox = await doneTaskCheckbox.boundingBox();

    expect(activeBox).not.toBeNull();
    expect(doneBox).not.toBeNull();

    // Assert the checkboxes share the same X coordinate (aligned vertically)
    expect(doneBox?.x).toBe(activeBox?.x);
  });

  test('sidebar perfectly aligns with quadrants top and bottom', async ({ page }) => {
    // Mock the chart list API
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-alignment',
            name: 'Alignment Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 0,
          },
        ]),
      });
    });

    // Mock the specific chart API
    await page.route(/\/api\/charts\/chart-alignment$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-alignment',
          name: 'Alignment Board',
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

    // Navigate to the app
    await page.goto('/');

    const sidebar = page.locator('.sidebar');
    // Get the first and last quadrants in the DOM (top-left and bottom-right in grid)
    const firstQuadrant = page.locator('.quadrant').first();
    const lastQuadrant = page.locator('.quadrant').last();

    await expect(sidebar).toBeVisible();
    await expect(firstQuadrant).toBeVisible();
    await expect(lastQuadrant).toBeVisible();

    const sidebarBox = await sidebar.boundingBox();
    const topQuadrantBox = await firstQuadrant.boundingBox();
    const bottomQuadrantBox = await lastQuadrant.boundingBox();

    expect(sidebarBox).not.toBeNull();
    expect(topQuadrantBox).not.toBeNull();
    expect(bottomQuadrantBox).not.toBeNull();

    // Top alignment
    expect(sidebarBox?.y).toBe(topQuadrantBox?.y);

    // Bottom alignment
    const sidebarBottom = sidebarBox!.y + sidebarBox!.height;
    const quadrantBottom = bottomQuadrantBox!.y + bottomQuadrantBox!.height;
    expect(sidebarBottom).toBe(quadrantBottom);
  });

  test('sidebar left/right margins equal quadrant gap', async ({ page }) => {
    // Mock the chart list API
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-alignment',
            name: 'Alignment Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 0,
          },
        ]),
      });
    });

    // Mock the specific chart API
    await page.route(/\/api\/charts\/chart-alignment$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-alignment',
          name: 'Alignment Board',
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

    const sidebar = page.locator('.sidebar');
    const firstQuadrant = page.locator('.quadrant').first();
    // In a 2x2 grid, the second quadrant is to the right of the first
    const secondQuadrant = page.locator('.quadrant').nth(1);

    await expect(sidebar).toBeVisible();
    await expect(firstQuadrant).toBeVisible();
    await expect(secondQuadrant).toBeVisible();

    const sidebarBox = await sidebar.boundingBox();
    const q1Box = await firstQuadrant.boundingBox();
    const q2Box = await secondQuadrant.boundingBox();

    // The gap between Q1 and Q2
    const quadrantGap = q2Box!.x - (q1Box!.x + q1Box!.width);
    
    // Left margin of the sidebar (from screen edge)
    const sidebarLeftMargin = sidebarBox!.x;

    // Right margin of the sidebar (gap between sidebar and quadrants)
    const sidebarRightGap = q1Box!.x - (sidebarBox!.x + sidebarBox!.width);

    // All should be exactly equal
    expect(sidebarLeftMargin).toBe(quadrantGap);
    expect(sidebarRightGap).toBe(quadrantGap);
  });

  test('sidebar header is exactly the same height as quadrant header', async ({ page }) => {
    // Mock the API identically
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([{ id: 'chart-alignment', name: 'Alignment Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z', isReadOnly: false, itemCount: 0 }]),
      });
    });
    await page.route(/\/api\/charts\/chart-alignment$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-alignment', name: 'Alignment Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: { urgentImportant: [], importantNotUrgent: [], urgentNotImportant: [], notUrgentNotImportant: [] },
        }),
      });
    });

    await page.goto('/');

    const sidebarHeader = page.locator('.sidebar-header');
    const quadrantHeader = page.locator('.quadrant-header').first();

    await expect(sidebarHeader).toBeVisible();
    await expect(quadrantHeader).toBeVisible();

    const sidebarBox = await sidebarHeader.boundingBox();
    const quadrantBox = await quadrantHeader.boundingBox();

    expect(sidebarBox).not.toBeNull();
    expect(quadrantBox).not.toBeNull();

    // Height should be exactly the same
    expect(sidebarBox?.height).toBe(quadrantBox?.height);
  });

  test('quadrant footer height equals quadrant header height in both default and input mode', async ({ page }) => {
    // Mock the API identically
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([{ id: 'chart-alignment', name: 'Alignment Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z', isReadOnly: false, itemCount: 0 }]),
      });
    });
    await page.route(/\/api\/charts\/chart-alignment$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-alignment', name: 'Alignment Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: { urgentImportant: [], importantNotUrgent: [], urgentNotImportant: [], notUrgentNotImportant: [] },
        }),
      });
    });

    await page.goto('/');

    const quadrantHeader = page.locator('.quadrant-header').first();
    const quadrantFooter = page.locator('.quadrant-footer').first();
    const btnAddItem = quadrantFooter.locator('.btn-add-item');

    await expect(quadrantHeader).toBeVisible();
    await expect(quadrantFooter).toBeVisible();

    const headerBox = await quadrantHeader.boundingBox();
    let footerBox = await quadrantFooter.boundingBox();

    expect(headerBox).not.toBeNull();
    expect(footerBox).not.toBeNull();
    expect(footerBox?.height).toBe(headerBox?.height);

    // Switch to input mode
    await btnAddItem.click();
    const addInput = quadrantFooter.locator('.add-input');
    await expect(addInput).toBeVisible();

    footerBox = await quadrantFooter.boundingBox();
    expect(footerBox).not.toBeNull();
    expect(footerBox?.height).toBe(headerBox?.height);
  });
});
