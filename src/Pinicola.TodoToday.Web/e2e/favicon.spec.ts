import { test, expect } from '@playwright/test';

test.describe('Favicon E2E Verification', () => {
  test('should link to favicon.svg in HTML head', async ({ page }) => {
    await page.goto('/');

    const faviconLink = page.locator('head link[rel="icon"][type="image/svg+xml"]');
    await expect(faviconLink).toHaveAttribute('href', 'favicon.svg');
  });

  test('should serve favicon.svg with 200 OK and valid SVG content', async ({ request }) => {
    const response = await request.get('/favicon.svg');
    expect(response.status()).toBe(200);

    const body = await response.text();
    expect(body).toContain('<svg');
    expect(body).toContain('viewBox="0 0 512 512"');
    expect(body).toContain('checkGrad');
  });

  test('should render favicon.svg directly in browser viewport', async ({ page }) => {
    await page.goto('/favicon.svg');
    const svg = page.locator('svg');
    await expect(svg).toBeVisible();
    await expect(svg).toHaveAttribute('viewBox', '0 0 512 512');
  });
});
