import { test, expect } from '@playwright/test';

test.describe('Todo Today Web Application E2E', () => {
  test('should render sidebar and load charts on open', async ({ page }) => {
    // Mock API listCharts endpoint specifically for /api/charts
    await page.route(/\/api\/charts$/, async (route) => {
      if (route.request().method() === 'GET') {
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
              isReadOnly: false, itemCount: 3,
            },
            {
              id: 'chart-2',
              name: 'Personal Board',
              createdAt: '2026-01-01T00:00:00Z',
              updatedAt: '2026-01-01T00:00:00Z',
              isReadOnly: false, itemCount: 1,
            },
          ]),
        });
      } else {
        await route.continue();
      }
    });

    // Mock API getChart endpoint specifically for /api/charts/chart-1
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
                title: 'Urgent Work Task',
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

    // Verify sidebar renders both charts
    await expect(page.locator('.chart-name')).toHaveCount(2);
    await expect(page.locator('.chart-name').nth(0)).toHaveText('Work Board');
    await expect(page.locator('.chart-name').nth(1)).toHaveText('Personal Board');

    // Verify active board renders items
    await expect(page.locator('.todo-title')).toHaveText('Urgent Work Task');
  });

  test('should require explicit confirmation when creating a chart', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      if (route.request().method() === 'GET') {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify([]),
        });
      } else if (route.request().method() === 'POST') {
        const payload = route.request().postDataJSON();
        await route.fulfill({
          status: 201,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({
            id: 'chart-created',
            name: payload.name,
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
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    // Click + button
    await page.click('#btn-new-chart');

    // Input box should appear
    const input = page.locator('#input-new-chart');
    await expect(input).toBeVisible();

    // Type custom name
    await input.fill('E2E Test Chart');

    // Click confirm ✓ button
    await page.click('#btn-confirm-create');

    // Input box should be hidden
    await expect(input).not.toBeVisible();
  });

  test('should show deletion in progress indicator and remove chart when deleted', async ({ page }) => {
    let deleted = false;

    await page.route(/\/api\/charts$/, async (route) => {
      if (route.request().method() === 'GET') {
        const charts = deleted
          ? [
              {
                id: 'chart-2',
                name: 'Personal Board',
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
                isReadOnly: false, itemCount: 1,
              },
            ]
          : [
              {
                id: 'chart-1',
                name: 'Work Board',
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
                isReadOnly: false, itemCount: 3,
              },
              {
                id: 'chart-2',
                name: 'Personal Board',
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
                isReadOnly: false, itemCount: 1,
              },
            ];
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify(charts),
        });
      } else {
        await route.continue();
      }
    });

    await page.route(/\/api\/charts\/chart-1$/, async (route) => {
      if (route.request().method() === 'GET') {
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
      } else if (route.request().method() === 'DELETE') {
        deleted = true;
        await new Promise((resolve) => setTimeout(resolve, 300));
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({ message: 'Deleted' }),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    // Verify initial count
    await expect(page.locator('.chart-name')).toHaveCount(2);

    // Hover over chart-1 and click delete button
    await page.locator('#chart-item-chart-1').hover();
    await page.locator('#chart-item-chart-1 button[title="Delete"]').click();

    // Confirm button ✓ should appear
    const confirmBtn = page.locator('#btn-confirm-delete-chart-1');
    await expect(confirmBtn).toBeVisible();

    // Click confirm deletion button
    await confirmBtn.click();

    // In-progress indicator should appear while DELETE API call is pending
    const deletingIndicator = page.locator('#deleting-indicator-chart-1');
    await expect(deletingIndicator).toBeVisible();
    await expect(deletingIndicator).toHaveText('Deleting...');

    // Once deletion API completes, chart-1 disappears and remaining chart is Personal Board
    await expect(page.locator('.chart-name')).toHaveCount(1);
    await expect(page.locator('.chart-name').nth(0)).toHaveText('Personal Board');
  });

  test('should auto-focus input when clicking Add item in a quadrant and create item on Enter', async ({ page }) => {
    let itemAdded = false;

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
            isReadOnly: false, itemCount: itemAdded ? 1 : 0,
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
            urgentImportant: itemAdded
              ? [
                  {
                    id: 'item-new',
                    title: 'New Quadrant Task',
                    description: '',
                    status: 'active',
                    sortOrder: 0,
                    createdAt: '2026-01-01T00:00:00Z',
                    updatedAt: '2026-01-01T00:00:00Z',
                  },
                ]
              : [],
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.route(/\/api\/charts\/chart-1\/items$/, async (route) => {
      if (route.request().method() === 'POST') {
        itemAdded = true;
        const payload = route.request().postDataJSON();
        expect(payload.title).toBe('New Quadrant Task');
        expect(payload.quadrant).toBe('urgentImportant');
        await route.fulfill({
          status: 201,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({
            id: 'item-new',
            title: payload.title,
            status: 'active',
            sortOrder: 0,
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
          }),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    // Click Add item button in urgentImportant quadrant
    await page.click('#btn-add-item-urgentImportant');

    // Input should be visible AND focused automatically
    const input = page.locator('#input-add-item-urgentImportant');
    await expect(input).toBeVisible();
    await expect(input).toBeFocused();

    // Type text and press Enter key to submit
    await page.keyboard.type('New Quadrant Task');
    await page.keyboard.press('Enter');

    // Verify item renders on the board
    await expect(page.locator('.todo-title')).toHaveText('New Quadrant Task');
  });

  test('should focus the next quadrant add item textbox when pressing Tab', async ({ page }) => {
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

    // Given I have focus on the text box to add an item in urgentImportant quadrant
    await page.click('#btn-add-item-urgentImportant');
    const input1 = page.locator('#input-add-item-urgentImportant');
    await expect(input1).toBeFocused();

    // When I press Tab on my keyboard
    await page.keyboard.press('Tab');

    // Then I should have focus on the textbox to add an item in the next quadrant (importantNotUrgent)
    const input2 = page.locator('#input-add-item-importantNotUrgent');
    await expect(input2).toBeVisible();
    await expect(input2).toBeFocused();

    // Tab again to next quadrant (urgentNotImportant)
    await page.keyboard.press('Tab');
    const input3 = page.locator('#input-add-item-urgentNotImportant');
    await expect(input3).toBeVisible();
    await expect(input3).toBeFocused();
  });

  test('should enable scrollbar in quadrant when populated with many items', async ({ page }) => {
    const manyItems = Array.from({ length: 15 }, (_, i) => ({
      id: `item-${i + 1}`,
      title: `Task #${i + 1} - A long descriptive title to fill quadrant height`,
      description: '',
      status: 'active',
      sortOrder: i,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    }));

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Full Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 15,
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
          name: 'Full Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: manyItems,
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.goto('/');

    const quadrantBody = page.locator('.quadrant-body').first();
    await expect(quadrantBody).toBeVisible();

    // Verify scrollHeight > clientHeight indicating content scrollability
    const isScrollable = await quadrantBody.evaluate((el) => el.scrollHeight > el.clientHeight);
    expect(isScrollable).toBe(true);
  });

  test('should toggle layout between 2x2 grid and 4 vertical columns', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Layout Test Board',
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
          name: 'Layout Test Board',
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

    const boardGrid = page.locator('.board-grid');
    // Initially layout-grid (or whatever default)
    await expect(boardGrid).toHaveClass(/layout-grid/);

    // Click toggle button next to refresh button
    await page.click('#btn-toggle-layout');

    // Should switch to layout-vertical
    await expect(boardGrid).toHaveClass(/layout-vertical/);

    // Should switch back to layout-grid
    await page.click('#btn-toggle-layout');
    await expect(boardGrid).toHaveClass(/layout-grid/);
  });

  test('should correctly render statusIcon for all todo item statuses', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Status Icon Board',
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
          name: 'Status Icon Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Active Task Item',
                description: '',
                status: 'active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-2',
                title: 'Done Task Item',
                description: '',
                status: 'done',
                sortOrder: 1,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-3',
                title: 'Postponed Task Item',
                description: '',
                status: 'postponed',
                sortOrder: 2,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-4',
                title: 'Cancelled Task Item',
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

    const todoCards = page.locator('.todo-card');
    await expect(todoCards).toHaveCount(4);

    // Item 1 (Active): check-btn has no text icon, no status badge
    await expect(todoCards.nth(0).locator('.check-btn')).toHaveText('');
    await expect(todoCards.nth(0).locator('.status-badge')).toHaveCount(0);

    // Item 2 (Done): check-btn has '\u{f012c}' and status badge has '\u{f012c}'
    await expect(todoCards.nth(1).locator('.check-btn')).toHaveText(/\u{f012c}/u);
    await expect(todoCards.nth(1).locator('.status-badge')).toHaveText(/\u{f012c}/u);

    // Item 3 (Postponed): check-btn has '\u{f04b2}' and status badge has '\u{f04b2}'
    await expect(todoCards.nth(2).locator('.check-btn')).toHaveText(/\u{f04b2}/u);
    await expect(todoCards.nth(2).locator('.status-badge')).toHaveText(/\u{f04b2}/u);

    // Item 4 (Cancelled): check-btn has '\u{f0156}' and status badge has '\u{f0156}'
    await expect(todoCards.nth(3).locator('.check-btn')).toHaveText(/\u{f0156}/u);
    await expect(todoCards.nth(3).locator('.status-badge')).toHaveText(/\u{f0156}/u);
  });

  test('should enable scrollbar in quadrant when in vertical mode with many items', async ({ page }) => {
    const manyItems = Array.from({ length: 15 }, (_, i) => ({
      id: `vertical-item-${i + 1}`,
      title: `Vertical Task #${i + 1} - Long task description to test vertical column scrollbar`,
      description: '',
      status: 'active',
      sortOrder: i,
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
    }));

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Vertical Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 15,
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
          name: 'Vertical Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: manyItems,
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.goto('/');

    // Toggle to vertical layout if not already in vertical mode
    const boardGrid = page.locator('.board-grid');
    const isVertical = await boardGrid.evaluate((el) => el.classList.contains('layout-vertical'));
    if (!isVertical) {
      await page.click('#btn-toggle-layout');
      await expect(boardGrid).toHaveClass(/layout-vertical/);
    }

    const quadrantBody = page.locator('.quadrant-body').first();
    await expect(quadrantBody).toBeVisible();

    // Verify scrollHeight > clientHeight indicating internal vertical scrollbar activation
    const isScrollable = await quadrantBody.evaluate((el) => el.scrollHeight > el.clientHeight);
    expect(isScrollable).toBe(true);

    // Verify clientHeight of quadrantBody is strictly less than scrollHeight and bounded by board height
    const dimensions = await quadrantBody.evaluate((el) => ({
      clientHeight: el.clientHeight,
      scrollHeight: el.scrollHeight,
      offsetHeight: el.offsetHeight,
    }));
    expect(dimensions.clientHeight).toBeGreaterThan(0);
    expect(dimensions.scrollHeight).toBeGreaterThan(dimensions.clientHeight);
  });

  test('should preserve task position when marked as postponed', async ({ page }) => {
    let item1Status = 'active';

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Postpone Test Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 2,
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
          name: 'Postpone Test Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'First Task',
                description: '',
                status: item1Status,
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

    await page.route(/\/api\/charts\/chart-1\/items\/item-1$/, async (route) => {
      if (route.request().method() === 'PUT') {
        item1Status = 'postponed';
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({
            id: 'item-1',
            title: 'First Task',
            description: '',
            status: 'postponed',
            sortOrder: 0,
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
          }),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    const titles = page.locator('.todo-title');
    await expect(titles.nth(0)).toHaveText('First Task');
    await expect(titles.nth(1)).toHaveText('Second Task');

    // Hover over First Task and click postponed button
    await page.locator('.todo-card').nth(0).hover();
    await page.locator('.todo-card').nth(0).locator('.action-btn.postponed').click();

    // Verify First Task stays at top (index 0) and gains status-postponed class
    await expect(titles.nth(0)).toHaveText('First Task');
    await expect(titles.nth(1)).toHaveText('Second Task');
    await expect(page.locator('.todo-card').nth(0)).toHaveClass(/status-postponed/);
  });

  test('should toggle active items filter and respect search bypass', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([{ id: 'chart-1', name: 'Filter Test Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z', isReadOnly: false, itemCount: 2 }])
      });
    });

    await page.route(/\/api\/charts\/chart-1$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-1',
          name: 'Filter Test Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              { id: 'item-1', title: 'Active Task', description: '', status: 'active', sortOrder: 0, createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z' },
              { id: 'item-2', title: 'Postponed Task', description: '', status: 'postponed', sortOrder: 1, createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z' }
            ],
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: []
          }
        })
      });
    });

    await page.goto('/');

    const titles = page.locator('.todo-title');
    await expect(titles).toHaveCount(2);

    // Toggle "Show Active items only" filter
    await page.click('#btn-filter-active');

    // Verify only the active task is visible
    await expect(titles).toHaveCount(1);
    await expect(titles.nth(0)).toHaveText('Active Task');

    // Press Ctrl+F and search for the postponed task
    await page.keyboard.press('Control+f');
    const searchInput = page.locator('.search-input');
    await searchInput.fill('postponed');

    // Verify the postponed task is found (filter bypassed)
    await expect(titles).toHaveCount(1);
    await expect(titles.nth(0)).toHaveText('Postponed Task');

    // Press Escape to clear search, verifying filter resumes
    await page.keyboard.press('Escape');
    await expect(titles).toHaveCount(1);
    await expect(titles.nth(0)).toHaveText('Active Task');
  });

  test('should toggle search overlay and filter items', async ({ page }) => {
    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Search Test Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false, itemCount: 2,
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
          name: 'Search Test Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Buy groceries',
                description: '',
                status: 'active',
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-2',
                title: 'Call John',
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

    const titles = page.locator('.todo-title');
    await expect(titles).toHaveCount(2);

    // Press Ctrl+F
    await page.keyboard.press('Control+f');

    const searchInput = page.locator('.search-input');
    await expect(searchInput).toBeVisible();
    await expect(searchInput).toBeFocused();

    // Search for "john"
    await searchInput.fill('john');
    await expect(titles).toHaveCount(1);
    await expect(titles.nth(0)).toHaveText('Call John');

    // Press Ctrl+F again while search is active -> should select all text
    await page.keyboard.press('Control+f');
    await expect.poll(async () => {
      return await page.evaluate(() => {
        const input = document.querySelector('.search-input') as HTMLInputElement;
        return input.value.substring(input.selectionStart ?? 0, input.selectionEnd ?? 0);
      });
    }).toBe('john');

    // Typing immediately replaces the selected text
    await page.keyboard.type('groceries');
    await expect(titles).toHaveCount(1);
    await expect(titles.nth(0)).toHaveText('Buy groceries');

    // Press Escape to close search
    await page.keyboard.press('Escape');
    await expect(searchInput).not.toBeVisible();
    await expect(titles).toHaveCount(2);
  });

  test('should un-postpone task back to active when clicking postpone on an already postponed task', async ({ page }) => {
    let itemStatus = 'postponed';

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Unpostpone Test Board',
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
          name: 'Unpostpone Test Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Postponed Task Item',
                description: '',
                status: itemStatus,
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

    await page.route(/\/api\/charts\/chart-1\/items\/item-1$/, async (route) => {
      if (route.request().method() === 'PUT') {
        const payload = route.request().postDataJSON();
        expect(payload.status).toBe('active'); // Revert to Active
        itemStatus = 'active';
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({
            id: 'item-1',
            title: 'Postponed Task Item',
            description: '',
            status: 'active',
            sortOrder: 0,
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
          }),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    const card = page.locator('.todo-card').nth(0);
    await expect(card).toHaveClass(/status-postponed/);

    await card.hover();
    await card.locator('.action-btn.postponed').click();

    await expect(card).toHaveClass(/status-active/);
  });

  test('should toggle started state and display play/pause button with glowing effect', async ({ page }) => {
    let itemIsStarted = false;

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-1',
            name: 'Started Test Board',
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
          name: 'Started Test Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Started Task Item',
                description: '',
                status: 'active',
                isStarted: itemIsStarted,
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

    await page.route(/\/api\/charts\/chart-1\/items\/item-1$/, async (route) => {
      if (route.request().method() === 'PUT') {
        const payload = route.request().postDataJSON();
        expect(payload.isStarted).toBe(!itemIsStarted);
        itemIsStarted = payload.isStarted;
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({
            id: 'item-1',
            title: 'Started Task Item',
            description: '',
            status: 'active',
            isStarted: itemIsStarted,
            sortOrder: 0,
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
          }),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    const card = page.locator('.todo-card').nth(0);
    const playBtn = card.locator('.action-btn.play-btn');

    // Initially not started
    await expect(card).not.toHaveClass(/is-started/);

    // Hover to show actions and click play
    await card.hover();
    await expect(playBtn).toHaveText(/\u{f040a}/u);
    await playBtn.click();

    // After click, it should have is-started and button changes to pause
    await expect(card).toHaveClass(/is-started/);
    await card.hover();
    await expect(playBtn).toHaveText(/\u{f03e4}/u);
  });

  test('header item-count starts at zero and increments when completing or postponing tasks', async ({ page }) => {
    let task1Status = 'Active';
    let task2Status = 'Active';

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([{ id: 'chart-counter', name: 'Counter Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z', isReadOnly: false, itemCount: 2 }]),
      });
    });

    await page.route(/\/api\/charts\/chart-counter$/, async (route) => {
      await route.fulfill({
        status: 200, contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-counter', name: 'Counter Board', createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false, quadrants: {
            urgentImportant: [
              { id: 'item-1', title: 'Task 1', description: '', status: task1Status, isStarted: false, sortOrder: 0, createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z' },
              { id: 'item-2', title: 'Task 2', description: '', status: task2Status, isStarted: false, sortOrder: 1, createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z' },
            ],
            importantNotUrgent: [], urgentNotImportant: [], notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.route(/\/api\/charts\/chart-counter\/items\/(item-1|item-2)$/, async (route) => {
      if (route.request().method() === 'PUT') {
        const body = route.request().postDataJSON();
        if (route.request().url().includes('item-1')) {
          task1Status = body.status ?? task1Status;
        } else {
          task2Status = body.status ?? task2Status;
        }
        await route.fulfill({
          status: 200, contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({ id: 'item', title: 'Task', description: '', status: body.status, isStarted: false, sortOrder: 0, createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z' }),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    const doHeader = page.locator('#quadrant-header-urgentImportant');
    const itemCount = doHeader.locator('.item-count');

    // Initially with 2 active items, item-count starts at 0/2
    await expect(itemCount).toHaveText('0/2');

    // Click checkbox to complete Task 1 -> increments to 1/2
    const task1CheckBtn = page.locator('.todo-card').nth(0).locator('.check-btn');
    await task1CheckBtn.click();
    await expect(itemCount).toHaveText('1/2');

    // Click postpone on Task 2 -> increments to 2/2
    const task2Card = page.locator('.todo-card').nth(1);
    await task2Card.hover();
    const postponeBtn = task2Card.locator('.action-btn.postponed');
    await postponeBtn.click();
    await expect(itemCount).toHaveText('2/2');

    // Uncheck Task 1 -> decrements back to 1/2
    await task1CheckBtn.click();
    await expect(itemCount).toHaveText('1/2');
  });

  test('should review active tasks one by one using arrow keys with decision animations', async ({ page }) => {
    const statuses: Record<string, string> = {
      'item-1': 'active',
      'item-2': 'active',
      'item-3': 'active',
      'item-4': 'active',
    };

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-review',
            name: 'Review Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false,
            itemCount: 4,
            activeItemCount: Object.values(statuses).filter((s) => s === 'active').length,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-review$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-review',
          name: 'Review Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false,
          quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Task to Postpone',
                description: '',
                status: statuses['item-1'],
                isStarted: false,
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
              {
                id: 'item-2',
                title: 'Task to Cancel',
                description: '',
                status: statuses['item-2'],
                isStarted: false,
                sortOrder: 1,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
            ],
            importantNotUrgent: [
              {
                id: 'item-3',
                title: 'Task to Complete',
                description: '',
                status: statuses['item-3'],
                isStarted: false,
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
            ],
            urgentNotImportant: [
              {
                id: 'item-4',
                title: 'Task to Skip',
                description: '',
                status: statuses['item-4'],
                isStarted: false,
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
            ],
            notUrgentNotImportant: [],
          },
        }),
      });
    });

    await page.route(/\/api\/charts\/chart-review\/items\/item-\d$/, async (route) => {
      if (route.request().method() === 'PUT') {
        const url = route.request().url();
        const match = url.match(/(item-\d)$/);
        const itemId = match ? match[1] : 'item-1';
        const body = route.request().postDataJSON();
        if (body.status) {
          statuses[itemId] = body.status;
        }
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({
            id: itemId,
            title: 'Updated Task',
            description: '',
            status: statuses[itemId],
            isStarted: false,
            sortOrder: 0,
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
          }),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    // Click Review button in sidebar
    const reviewBtn = page.locator('#btn-review-tasks');
    await expect(reviewBtn).toBeEnabled();
    await reviewBtn.click();

    const modal = page.locator('#task-review-modal');
    await expect(modal).toBeVisible();

    const cardTitle = page.locator('#review-card-title');
    const currentCard = page.locator('#review-current-card');

    // Task 1: Postpone (ArrowRight)
    await expect(cardTitle).toHaveText('Task to Postpone');
    await expect(page.locator('#review-progress-counter')).toHaveText('Task 1 of 4');
    await page.keyboard.press('ArrowRight');
    await expect(currentCard).toHaveClass(/animating-postpone/);

    // Task 2: Cancel (ArrowLeft)
    await expect(cardTitle).toHaveText('Task to Cancel');
    await expect(page.locator('#review-progress-counter')).toHaveText('Task 2 of 4');
    await page.keyboard.press('ArrowLeft');
    await expect(currentCard).toHaveClass(/animating-cancel/);

    // Task 3: Complete (ArrowUp)
    await expect(cardTitle).toHaveText('Task to Complete');
    await expect(page.locator('#review-progress-counter')).toHaveText('Task 3 of 4');
    await page.keyboard.press('ArrowUp');
    await expect(currentCard).toHaveClass(/animating-complete/);

    // Task 4: Skip (ArrowDown)
    await expect(cardTitle).toHaveText('Task to Skip');
    await expect(page.locator('#review-progress-counter')).toHaveText('Task 4 of 4');
    await page.keyboard.press('ArrowDown');
    await expect(currentCard).toHaveClass(/animating-skip/);

    // Review Summary screen should appear
    const summary = page.locator('#review-summary');
    await expect(summary).toBeVisible();
    await expect(page.locator('#stat-postponed')).toHaveText('1');
    await expect(page.locator('#stat-cancelled')).toHaveText('1');
    await expect(page.locator('#stat-completed')).toHaveText('1');
    await expect(page.locator('#stat-skipped')).toHaveText('1');

    // Close review modal
    await page.click('#btn-finish-review');
    await expect(modal).not.toBeVisible();

    // Verify statuses updated on the board
    expect(statuses['item-1']).toBe('postponed');
    expect(statuses['item-2']).toBe('cancelled');
    expect(statuses['item-3']).toBe('done');
    expect(statuses['item-4']).toBe('active');
  });

  test('should review which quadrant each task belongs to in quadrant review mode', async ({ page }) => {
    const taskQuadrants: Record<string, string> = {
      'item-1': 'urgentImportant',
      'item-2': 'importantNotUrgent',
      'item-3': 'urgentNotImportant',
    };

    const taskTitles: Record<string, string> = {
      'item-1': 'Task to Move to Schedule',
      'item-2': 'Task to Keep in Schedule',
      'item-3': 'Task to Move to Eliminate',
    };

    const buildChartResponse = () => {
      const quadrants: Record<string, unknown[]> = {
        urgentImportant: [],
        importantNotUrgent: [],
        urgentNotImportant: [],
        notUrgentNotImportant: [],
      };
      for (const [id, q] of Object.entries(taskQuadrants)) {
        quadrants[q].push({
          id,
          title: taskTitles[id],
          description: '',
          status: 'active',
          isStarted: false,
          sortOrder: quadrants[q].length,
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
        });
      }
      return {
        id: 'chart-q-review',
        name: 'Quadrant Review Board',
        createdAt: '2026-01-01T00:00:00Z',
        updatedAt: '2026-01-01T00:00:00Z',
        isReadOnly: false,
        quadrants,
      };
    };

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-q-review',
            name: 'Quadrant Review Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false,
            itemCount: 3,
            activeItemCount: 3,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-q-review$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify(buildChartResponse()),
      });
    });

    await page.route(/\/api\/charts\/chart-q-review\/items\/item-\d\/move$/, async (route) => {
      if (route.request().method() === 'PUT') {
        const url = route.request().url();
        const match = url.match(/(item-\d)\/move$/);
        const itemId = match ? match[1] : 'item-1';
        const body = route.request().postDataJSON();
        taskQuadrants[itemId] = body.targetQuadrant;
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify(buildChartResponse()),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    // Click Quadrant Review button in sidebar
    const quadrantReviewBtn = page.locator('#btn-review-quadrants');
    await expect(quadrantReviewBtn).toBeEnabled();
    await quadrantReviewBtn.click();

    const modal = page.locator('#task-review-modal');
    await expect(modal).toBeVisible();
    await expect(page.locator('#review-modal-title')).toHaveText('Quadrant Review');

    const cardTitle = page.locator('#review-card-title');
    const currentCard = page.locator('#review-current-card');

    // Task 1: Move from Do (urgentImportant) to Schedule (importantNotUrgent) via ArrowRight
    await expect(cardTitle).toHaveText('Task to Move to Schedule');
    await page.keyboard.press('ArrowRight');
    await expect(currentCard).toHaveClass(/animating-quadrant-importantNotUrgent/);

    // Task 2: Keep in Schedule (importantNotUrgent) via key '2'
    await expect(cardTitle).toHaveText('Task to Keep in Schedule');
    await page.keyboard.press('2');
    await expect(currentCard).toHaveClass(/animating-quadrant-importantNotUrgent/);

    // Task 3: Move from Delegate (urgentNotImportant) to Eliminate (notUrgentNotImportant) via ArrowDown
    await expect(cardTitle).toHaveText('Task to Move to Eliminate');
    await page.keyboard.press('ArrowDown');
    await expect(currentCard).toHaveClass(/animating-quadrant-notUrgentNotImportant/);

    // Quadrant Review Summary screen should appear
    const summary = page.locator('#review-summary');
    await expect(summary).toBeVisible();
    await expect(page.locator('#stat-moved')).toHaveText('2');
    await expect(page.locator('#stat-kept')).toHaveText('1');
    await expect(page.locator('#stat-quadrant-importantNotUrgent')).toHaveText('2');
    await expect(page.locator('#stat-quadrant-notUrgentNotImportant')).toHaveText('1');

    // Close review modal
    await page.click('#btn-finish-review');
    await expect(modal).not.toBeVisible();

    expect(taskQuadrants['item-1']).toBe('importantNotUrgent');
    expect(taskQuadrants['item-2']).toBe('importantNotUrgent');
    expect(taskQuadrants['item-3']).toBe('notUrgentNotImportant');
  });

  test('should sort tasks in a quadrant by confronting pairs with left and right arrow keys', async ({ page }) => {
    let currentOrder = ['task-c', 'task-a', 'task-b'];
    const taskMap: Record<string, string> = {
      'task-c': 'Low Priority Task C',
      'task-a': 'Top Priority Task A',
      'task-b': 'Middle Priority Task B',
    };

    const buildSortChartResponse = () => ({
      id: 'chart-sort',
      name: 'Sort Board',
      createdAt: '2026-01-01T00:00:00Z',
      updatedAt: '2026-01-01T00:00:00Z',
      isReadOnly: false,
      quadrants: {
        urgentImportant: currentOrder.map((id, idx) => ({
          id,
          title: taskMap[id],
          description: '',
          status: 'active',
          isStarted: false,
          sortOrder: idx,
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
        })),
        importantNotUrgent: [],
        urgentNotImportant: [],
        notUrgentNotImportant: [],
      },
    });

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-sort',
            name: 'Sort Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false,
            itemCount: 3,
            activeItemCount: 3,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-sort$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify(buildSortChartResponse()),
      });
    });

    await page.route(/\/api\/charts\/chart-sort\/reorder$/, async (route) => {
      if (route.request().method() === 'PUT') {
        const body = route.request().postDataJSON();
        currentOrder = body.urgentImportant;
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify(buildSortChartResponse()),
        });
      } else {
        await route.continue();
      }
    });

    await page.goto('/');

    // Click Sort Review button in sidebar
    const sortBtn = page.locator('#btn-review-sort');
    await expect(sortBtn).toBeEnabled();
    await sortBtn.click();

    const modal = page.locator('#task-review-modal');
    await expect(modal).toBeVisible();
    await expect(page.locator('#review-modal-title')).toHaveText('Quadrant Sort');

    const leftTitle = page.locator('#sort-left-title');
    const rightTitle = page.locator('#sort-right-title');

    // Comparison 1: Task C vs Task A -> press ArrowRight (Task A is more important)
    await expect(leftTitle).toHaveText('Low Priority Task C');
    await expect(rightTitle).toHaveText('Top Priority Task A');
    await page.keyboard.press('ArrowRight');

    // Comparison 2: Task A vs Task B -> press ArrowLeft (Task A is more important)
    await expect(leftTitle).toHaveText('Top Priority Task A');
    await expect(rightTitle).toHaveText('Middle Priority Task B');
    await page.keyboard.press('ArrowLeft');

    // Comparison 3: Task C vs Task B -> press ArrowRight (Task B is more important)
    await expect(leftTitle).toHaveText('Low Priority Task C');
    await expect(rightTitle).toHaveText('Middle Priority Task B');
    await page.keyboard.press('ArrowRight');

    // Sort Summary screen should appear with ranked tasks
    const summary = page.locator('#review-summary');
    await expect(summary).toBeVisible();
    await expect(page.locator('#stat-sort-comparisons')).toHaveText('3');

    const sortedTitles = page.locator('.sorted-task-title');
    await expect(sortedTitles).toHaveCount(3);
    await expect(sortedTitles.nth(0)).toHaveText('Top Priority Task A');
    await expect(sortedTitles.nth(1)).toHaveText('Middle Priority Task B');
    await expect(sortedTitles.nth(2)).toHaveText('Low Priority Task C');

    // Close modal and verify board order updated
    await page.click('#btn-finish-review');
    await expect(modal).not.toBeVisible();

    const boardTitles = page.locator('.todo-title');
    await expect(boardTitles.nth(0)).toHaveText('Top Priority Task A');
    await expect(boardTitles.nth(1)).toHaveText('Middle Priority Task B');
    await expect(boardTitles.nth(2)).toHaveText('Low Priority Task C');
  });

  test('should render Inbox quadrant on the right of the UI and allow adding items to it', async ({ page }) => {
    let inboxAdded = false;

    await page.route(/\/api\/charts$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify([
          {
            id: 'chart-inbox',
            name: 'Inbox Test Board',
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
            isReadOnly: false,
            itemCount: inboxAdded ? 1 : 0,
            activeItemCount: inboxAdded ? 1 : 0,
          },
        ]),
      });
    });

    await page.route(/\/api\/charts\/chart-inbox$/, async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        headers: { 'access-control-allow-origin': '*' },
        body: JSON.stringify({
          id: 'chart-inbox',
          name: 'Inbox Test Board',
          createdAt: '2026-01-01T00:00:00Z',
          updatedAt: '2026-01-01T00:00:00Z',
          isReadOnly: false,
          quadrants: {
            urgentImportant: [],
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
            inbox: inboxAdded
              ? [
                  {
                    id: 'inbox-item-1',
                    title: 'New Unsorted Idea',
                    description: '',
                    status: 'active',
                    isStarted: false,
                    sortOrder: 0,
                    createdAt: '2026-01-01T00:00:00Z',
                    updatedAt: '2026-01-01T00:00:00Z',
                  },
                ]
              : [],
          },
        }),
      });
    });

    await page.route(/\/api\/charts\/chart-inbox\/items$/, async (route) => {
      if (route.request().method() === 'POST') {
        const payload = route.request().postDataJSON();
        expect(payload.quadrant).toBe('inbox');
        expect(payload.title).toBe('New Unsorted Idea');
        inboxAdded = true;
        await route.fulfill({
          status: 201,
          contentType: 'application/json',
          headers: { 'access-control-allow-origin': '*' },
          body: JSON.stringify({
            id: 'inbox-item-1',
            title: payload.title,
            description: '',
            status: 'active',
            isStarted: false,
            sortOrder: 0,
            createdAt: '2026-01-01T00:00:00Z',
            updatedAt: '2026-01-01T00:00:00Z',
          }),
        });
      } else {
        await route.continue();
      }
    });

    await page.setViewportSize({ width: 1280, height: 800 });
    await page.goto('/');

    const inboxHeader = page.locator('#quadrant-header-inbox');
    const scheduleHeader = page.locator('#quadrant-header-importantNotUrgent');
    await expect(inboxHeader).toBeVisible();
    await expect(scheduleHeader).toBeVisible();

    // Verify Inbox quadrant is positioned to the right of the 2x2 matrix
    const inboxBox = await inboxHeader.boundingBox();
    const scheduleBox = await scheduleHeader.boundingBox();
    expect(inboxBox!.x).toBeGreaterThan(scheduleBox!.x + scheduleBox!.width);

    // Add an item to Inbox
    await page.click('#btn-add-item-inbox');
    const input = page.locator('#input-add-item-inbox');
    await expect(input).toBeVisible();
    await expect(input).toBeFocused();
    await page.keyboard.type('New Unsorted Idea');
    await page.keyboard.press('Enter');

    await expect(page.locator('#quadrant-inbox .todo-title')).toHaveText('New Unsorted Idea');
  });

  test('should display custom tooltip instantly when hovering a button with a title attribute', async ({
    page,
  }) => {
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
            isReadOnly: false,
            itemCount: 1,
            activeItemCount: 1,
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
          isReadOnly: false,
          quadrants: {
            urgentImportant: [
              {
                id: 'item-1',
                title: 'Urgent Task',
                description: '',
                status: 'active',
                isStarted: false,
                sortOrder: 0,
                createdAt: '2026-01-01T00:00:00Z',
                updatedAt: '2026-01-01T00:00:00Z',
              },
            ],
            importantNotUrgent: [],
            urgentNotImportant: [],
            notUrgentNotImportant: [],
            inbox: [],
          },
        }),
      });
    });

    await page.goto('/');

    const tooltip = page.locator('#custom-tooltip');
    await expect(tooltip).toBeHidden();

    // Hover over Refresh button
    const refreshBtn = page.locator('#btn-refresh-charts');
    await refreshBtn.hover();
    await expect(tooltip).toBeVisible();
    await expect(tooltip).toHaveText('Refresh chart list');

    // Hover over New chart button
    const newChartBtn = page.locator('#btn-new-chart');
    await newChartBtn.hover();
    await expect(tooltip).toBeVisible();
    await expect(tooltip).toHaveText('New chart');

    // Move mouse away to empty area
    await page.mouse.move(600, 500);
    await expect(tooltip).toBeHidden();
  });
});
