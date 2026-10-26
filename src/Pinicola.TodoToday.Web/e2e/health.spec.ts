import { test, expect } from '@playwright/test';

test.describe('Web Health Check Endpoint', () => {
  test('should return 200 OK and Healthy status at /health', async ({ request }) => {
    const response = await request.get('/health');
    expect(response.status()).toBe(200);

    const data = await response.json();
    expect(data.status).toBe('Healthy');
  });
});
