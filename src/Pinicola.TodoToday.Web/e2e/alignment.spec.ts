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
                status: 'active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'task-done',
                title: 'Checked Task',
                description: '',
                status: 'done',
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
    // In a 2x2 grid, the second column's first quadrant is to the right of the first
    const secondQuadrant = page.locator('.grid-column').nth(1).locator('.quadrant').first();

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

  test('content fills 100% of vertical height when filtering for unfinished tasks', async ({ page }) => {
    await page.setViewportSize({ width: 1280, height: 800 });

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-height-test',
            name: 'Height Test Chart',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false,
            itemCount: 4,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-height-test$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-height-test',
          name: 'Height Test Chart',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false,
          quadrants: {
            urgentImportant: [
              {
                id: 't-1',
                title: 'Only unfinished task',
                description: '',
                status: 'active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
            ],
            importantNotUrgent: [
              {
                id: 't-2',
                title: 'Finished task',
                description: '',
                status: 'done',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
            ],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.goto('/');

    // Toggle filter to active only
    const filterBtn = page.locator('#btn-filter-active');
    await filterBtn.click();

    const mainContent = page.locator('.main-content');
    const sidebar = page.locator('#chart-sidebar');
    const boardGrid = page.locator('.board-grid');

    await expect(mainContent).toBeVisible();
    await expect(sidebar).toBeVisible();

    const mainBox = await mainContent.boundingBox();
    const sidebarBox = await sidebar.boundingBox();
    const gridBox = await boardGrid.boundingBox();

    expect(mainBox).not.toBeNull();
    expect(sidebarBox).not.toBeNull();
    expect(gridBox).not.toBeNull();

    // Height of main content should fill the container (800 viewport - 24 padding = 776)
    expect(mainBox!.height).toBe(776);
    // Main content bottom should align with sidebar bottom
    expect(Math.round(mainBox!.y + mainBox!.height)).toBe(Math.round(sidebarBox!.y + sidebarBox!.height));
    // Board grid height should fill main content
    expect(gridBox!.height).toBe(776);

    // The bottom quadrants of both columns should reach the bottom of the grid
    const bottomQuad1 = page.locator('.grid-column').first().locator('app-quadrant').last();
    const bottomQuad2 = page.locator('.grid-column').last().locator('app-quadrant').last();
    const b1Box = await bottomQuad1.boundingBox();
    const b2Box = await bottomQuad2.boundingBox();

    expect(Math.round(b1Box!.y + b1Box!.height)).toBe(Math.round(mainBox!.y + mainBox!.height));
    expect(Math.round(b2Box!.y + b2Box!.height)).toBe(Math.round(mainBox!.y + mainBox!.height));
  });

  test('quadrants in 2x2 grid layout can be folded by clicking header, letting sibling expand', async ({ page }) => {
    await page.setViewportSize({ width: 1280, height: 800 });

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([{ id: 'chart-fold', name: 'Fold Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z', isReadOnly: false, itemCount: 0 }]),
      });
    });
    await page.route(/\/api\/charts\/chart-fold$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-fold', name: 'Fold Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: { urgentImportant: [], importantNotUrgent: [], urgentNotImportant: [], notUrgentNotImportant: [] },
        }),
      });
    });

    await page.goto('/');

    const doHeader = page.locator('#quadrant-header-urgentImportant');
    const doQuadrant = page.locator('.grid-column').first().locator('app-quadrant').first();
    const delegateQuadrant = page.locator('.grid-column').first().locator('app-quadrant').last();
    const scheduleQuadrant = page.locator('.grid-column').last().locator('app-quadrant').first();

    await expect(doHeader).toBeVisible();

    // Initially both Do and Delegate are roughly equal in height (around 380px)
    const initialDoBox = await doQuadrant.boundingBox();
    const initialDelegateBox = await delegateQuadrant.boundingBox();
    const initialScheduleBox = await scheduleQuadrant.boundingBox();

    expect(Math.abs(initialDoBox!.height - initialDelegateBox!.height)).toBeLessThan(5);

    // Click Do header to fold it
    await doHeader.click();

    // Do should collapse to 38px
    await expect(async () => {
      const foldedDoBox = await doQuadrant.boundingBox();
      expect(foldedDoBox!.height).toBe(38);
    }).toPass();

    // Delegate should expand to fill the remaining column height (> 700px)
    await expect(async () => {
      const expandedDelegateBox = await delegateQuadrant.boundingBox();
      expect(expandedDelegateBox!.height).toBeGreaterThan(700);
    }).toPass();

    // Sibling column (Schedule) should remain unaffected (~380px)
    const currentScheduleBox = await scheduleQuadrant.boundingBox();
    expect(Math.abs(currentScheduleBox!.height - initialScheduleBox!.height)).toBeLessThan(5);

    // Click Do header again to unfold
    await doHeader.click();

    // Do should restore to roughly equal height
    await expect(async () => {
      const restoredDoBox = await doQuadrant.boundingBox();
      expect(Math.abs(restoredDoBox!.height - initialDoBox!.height)).toBeLessThan(5);
    }).toPass();
  });

  test('quadrants in vertical layout fold vertically into slim strip when clicking header', async ({ page }) => {
    await page.setViewportSize({ width: 1280, height: 800 });

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([{ id: 'chart-fold', name: 'Fold Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z', isReadOnly: false, itemCount: 0 }]),
      });
    });
    await page.route(/\/api\/charts\/chart-fold$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-fold', name: 'Fold Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: { urgentImportant: [], importantNotUrgent: [], urgentNotImportant: [], notUrgentNotImportant: [] },
        }),
      });
    });

    await page.goto('/');

    // Switch to vertical layout
    const toggleLayoutBtn = page.locator('#btn-toggle-layout');
    await toggleLayoutBtn.click();

    const doHeader = page.locator('#quadrant-header-urgentImportant');
    const scheduleHeader = page.locator('#quadrant-header-importantNotUrgent');
    await expect(doHeader).toBeVisible();

    const initialScheduleBox = await scheduleHeader.boundingBox();

    // Click Do header to fold
    await doHeader.click();

    // Do should now show vertical strip (#quadrant-strip-urgentImportant)
    const doStrip = page.locator('#quadrant-strip-urgentImportant');
    await expect(doStrip).toBeVisible();

    await expect(async () => {
      const stripBox = await doStrip.boundingBox();
      expect(stripBox!.width).toBeLessThanOrEqual(44);
      expect(stripBox!.width).toBeGreaterThanOrEqual(40);
      // Height of vertical strip should span full height
      expect(stripBox!.height).toBeGreaterThan(700);

      // Strip label should be vertically aligned to the top (under icon), not in the middle
      const labelBox = await doStrip.locator('.strip-label').boundingBox();
      expect(labelBox!.y - stripBox!.y).toBeLessThan(80);

      // Strip count should also be on top, right after the label, and rotated
      const countBox = await doStrip.locator('.strip-count').boundingBox();
      expect(countBox!.y).toBeGreaterThan(labelBox!.y);
      expect(countBox!.y - stripBox!.y).toBeLessThan(160);
      const writingMode = await doStrip.locator('.strip-count').evaluate((el) => getComputedStyle(el).writingMode);
      expect(writingMode).toBe('vertical-rl');
    }).toPass();

    // Remaining columns should have expanded horizontally (Schedule width increases)
    await expect(async () => {
      const expandedScheduleBox = await scheduleHeader.boundingBox();
      expect(expandedScheduleBox!.width).toBeGreaterThan(initialScheduleBox!.width);
    }).toPass();

    // Clicking the vertical strip should unfold it
    await doStrip.click();
    await expect(doHeader).toBeVisible();

    await expect(async () => {
      const restoredDoBox = await doHeader.boundingBox();
      expect(restoredDoBox!.width).toBeGreaterThan(150);
    }).toPass();
  });

  test('left sidebar can be folded by clicking header, collapsing into slim vertical strip', async ({ page }) => {
    await page.setViewportSize({ width: 1280, height: 800 });

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([{ id: 'chart-sidebar-fold', name: 'Fold Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z', isReadOnly: false, itemCount: 0 }]),
      });
    });
    await page.route(/\/api\/charts\/chart-sidebar-fold$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-sidebar-fold', name: 'Fold Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: { urgentImportant: [], importantNotUrgent: [], urgentNotImportant: [], notUrgentNotImportant: [] },
        }),
      });
    });

    await page.goto('/');

    const sidebar = page.locator('#chart-sidebar');
    const sidebarHeader = page.locator('#sidebar-header');
    const firstQuadrant = page.locator('.quadrant').first();

    await expect(sidebarHeader).toBeVisible();
    const initialSidebarBox = await sidebar.boundingBox();
    expect(initialSidebarBox!.width).toBe(240);

    const initialQuadrantBox = await firstQuadrant.boundingBox();

    // Click sidebar header to fold
    await sidebarHeader.click();

    // Sidebar should collapse to ~44px
    const sidebarStrip = page.locator('#sidebar-strip');
    await expect(sidebarStrip).toBeVisible();

    await expect(async () => {
      const foldedBox = await sidebar.boundingBox();
      expect(foldedBox!.width).toBeLessThanOrEqual(44);
      expect(foldedBox!.width).toBeGreaterThanOrEqual(40);

      // Strip label should be top aligned
      const labelBox = await sidebarStrip.locator('.strip-label').boundingBox();
      expect(labelBox!.y - foldedBox!.y).toBeLessThan(80);
    }).toPass();

    // Main content / quadrants should expand horizontally
    await expect(async () => {
      const expandedQuadrantBox = await firstQuadrant.boundingBox();
      expect(expandedQuadrantBox!.width).toBeGreaterThan(initialQuadrantBox!.width);
    }).toPass();

    // Click strip to unfold
    await sidebarStrip.click();
    await expect(sidebarHeader).toBeVisible();

    await expect(async () => {
      const restoredBox = await sidebar.boundingBox();
      expect(restoredBox!.width).toBe(240);
    }).toPass();
  });

  test('completing a task does not introduce horizontal scroll in the quadrant', async ({ page }) => {
    await page.setViewportSize({ width: 1280, height: 800 });

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-scroll',
            name: 'Scroll Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false,
            itemCount: 1,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-scroll$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-scroll',
          name: 'Scroll Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false,
          quadrants: {
            inbox: [],
            urgentImportant: [
              {
                id: 'task-done',
                title: 'Completed Task',
                status: 'done',
                isStarted: false,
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

    const quadrantBody = page.locator('.quadrant-body').first();
    const statusBadge = page.locator('.todo-card.status-done .status-badge').first();

    await expect(quadrantBody).toBeVisible();
    await expect(statusBadge).toBeVisible();

    const scrollMetrics = await quadrantBody.evaluate((el) => ({
      scrollWidth: el.scrollWidth,
      clientWidth: el.clientWidth,
    }));

    expect(scrollMetrics.scrollWidth).toBeLessThanOrEqual(scrollMetrics.clientWidth);
  });
});
