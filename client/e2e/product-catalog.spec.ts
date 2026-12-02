import { expect, test } from '@playwright/test';

/**
 * End-to-end scenarios covering the full stack: Angular UI -> dev-server proxy -> ASP.NET Core API.
 */
test.describe('Product catalog', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
    await expect(page.getByRole('heading', { name: /Products/ })).toBeVisible();
  });

  test('adds a new product and shows it in the list', async ({ page }) => {
    // A unique code keeps the test independent of data created by previous runs.
    const code = `E2E-${Date.now()}`;

    await page.getByTestId('code-input').fill(code);
    await page.getByTestId('name-input').fill('E2E test product');
    await page.getByTestId('price-input').fill('123.45');
    await page.getByTestId('submit-button').click();

    const row = page.getByTestId('product-row').filter({ hasText: code });
    await expect(row).toBeVisible();
    await expect(row).toContainText('E2E test product');
    await expect(row).toContainText('123.45');

    // The form is cleared after a successful save.
    await expect(page.getByTestId('code-input')).toHaveValue('');
  });

  test('shows validation errors and does not submit an empty form', async ({ page }) => {
    const rowsBefore = await page.getByTestId('product-row').count();

    await page.getByTestId('submit-button').click();

    await expect(page.getByText('Code is required.')).toBeVisible();
    await expect(page.getByText('Name is required.')).toBeVisible();
    await expect(page.getByText('Price is required.')).toBeVisible();
    await expect(page.getByTestId('product-row')).toHaveCount(rowsBefore);
  });

  test('shows the API error when the product code already exists', async ({ page }) => {
    const code = `DUP-${Date.now()}`;

    for (let attempt = 0; attempt < 2; attempt++) {
      await page.getByTestId('code-input').fill(code);
      await page.getByTestId('name-input').fill('Duplicate product');
      await page.getByTestId('price-input').fill('10');
      await page.getByTestId('submit-button').click();
      if (attempt === 0) {
        await expect(page.getByTestId('product-row').filter({ hasText: code })).toBeVisible();
      }
    }

    await expect(page.getByTestId('submit-error')).toContainText('already exists');
  });
});
