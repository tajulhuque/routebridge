import { expect, test } from '@playwright/test'

test('broker evaluates a carrier and records an accepted tender', async ({ page }) => {
  await page.goto('/carriers')

  await expect(page.getByRole('heading', { name: 'Carrier assignment' })).toBeVisible()
  await page.getByRole('button', { name: /RB-1002/ }).click()

  const eligibleCarrier = page.locator('.carrier-row').filter({ hasText: 'Northstar Transport' })
  await expect(eligibleCarrier).toContainText('Eligible for Refrigerated')
  await eligibleCarrier.getByRole('button', { name: 'Tender load' }).click()

  await expect(page.getByText('Tender awaiting response')).toBeVisible()
  await page.getByRole('button', { name: 'Accept', exact: true }).click()
  await expect(page.getByText('Carrier accepted')).toBeVisible()
})
