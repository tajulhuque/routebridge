import { expect, test } from '@playwright/test'

test('broker creates a ready shipment and finds it on the load board', async ({ page }) => {
  await page.goto('/shipments/new')

  await page.getByPlaceholder('RB-1048').fill('RB-E2E-6001')
  await page.getByLabel('Customer').selectOption({ index: 1 })
  await page.getByLabel('Customer charge').fill('3200')
  await page.getByLabel('Carrier pay').fill('2600')

  const scheduledStops = page.locator('input[type="datetime-local"]')
  await scheduledStops.nth(0).fill('2026-09-01T09:00')
  await scheduledStops.nth(1).fill('2026-09-02T15:00')
  await page.getByRole('button', { name: 'Save & ready' }).click()

  await expect(page).toHaveURL(/\/shipments$/)
  await page.getByPlaceholder('Search reference number').fill('RB-E2E-6001')
  await page.getByRole('button', { name: 'Search' }).click()

  const row = page.getByRole('row').filter({ hasText: 'RB-E2E-6001' })
  await expect(row).toContainText('Ready for assignment')
  await expect(row).toContainText('$3,200.00')
})
