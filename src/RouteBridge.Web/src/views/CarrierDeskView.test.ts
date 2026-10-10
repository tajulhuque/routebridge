import { flushPromises, mount } from '@vue/test-utils'
import { afterEach, describe, expect, it, vi } from 'vitest'
import CarrierDeskView from './CarrierDeskView.vue'

describe('CarrierDeskView', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('explains eligibility and tenders an eligible carrier', async () => {
    const fetchMock = vi.fn().mockImplementation((path: string, options?: RequestInit) => {
      if (path.includes('/carrier-eligibility')) {
        return Promise.resolve({
          ok: true,
          json: async () => [
            {
              carrierId: 'carrier-1',
              carrierName: 'Northstar Transport',
              motorCarrierNumber: 'MC100001',
              insuranceExpirationDate: '2030-12-31',
              isEligible: true,
              reasonCodes: [],
            },
            {
              carrierId: 'carrier-2',
              carrierName: 'Legacy Freight',
              motorCarrierNumber: 'MC100002',
              insuranceExpirationDate: '2025-12-31',
              isEligible: false,
              reasonCodes: ['CarrierInactive', 'InsuranceExpired'],
            },
          ],
        })
      }
      if (path === '/api/shipments/shipment-1' && !options?.method) {
        return Promise.resolve({ ok: true, json: async () => ({ id: 'shipment-1', assignments: [] }) })
      }
      if (options?.method === 'POST') {
        return Promise.resolve({
          ok: true,
          json: async () => ({
            id: 'shipment-1',
            assignments: [{ id: 'assignment-1', carrierId: 'carrier-1', status: 0 }],
          }),
        })
      }
      return Promise.resolve({
        ok: true,
        json: async () => ({
          items: path.includes('status=1')
            ? [{
                id: 'shipment-1', referenceNumber: 'RB-1002', equipmentType: 1,
                status: 1, customerCharge: 3200, carrierPay: 2600, stopCount: 2,
              }]
            : [],
          page: 1, pageSize: 100, totalCount: 1, totalPages: 1,
        }),
      })
    })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(CarrierDeskView)
    await flushPromises()

    expect(wrapper.text()).toContain('Northstar Transport')
    expect(wrapper.text()).toContain('Carrier account is inactive')
    expect(wrapper.text()).toContain('Insurance is expired')

    await wrapper.get('.carrier-row .button-primary').trigger('click')
    await flushPromises()

    expect(fetchMock).toHaveBeenCalledWith(
      '/api/shipments/shipment-1/assignments',
      expect.objectContaining({ method: 'POST' }),
    )
    expect(wrapper.text()).toContain('Tender awaiting response')
  })
})
