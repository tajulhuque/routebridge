import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import DashboardView from './DashboardView.vue'

const RouterLinkStub = {
  template: '<a><slot /></a>',
}

describe('DashboardView', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows operational metrics and recent shipments from the API', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockImplementation((path: string) => {
        const responses: Record<string, unknown> = {
          '/api/dashboard': {
            totalShipments: 2,
            shipmentsByStatus: {},
            readyForAssignment: 1,
            deliveredMissingPod: 0,
            readyToInvoice: 0,
          },
          '/api/shipments': {
            items: [
              {
                id: 'shipment-1',
                referenceNumber: 'RB-1002',
                customerId: 'customer-1',
                equipmentType: 1,
                status: 1,
                customerCharge: 3200,
                carrierPay: 2600,
                stopCount: 2,
              },
            ],
            page: 1,
            pageSize: 20,
            totalCount: 1,
            totalPages: 1,
          },
          '/api/customers': [{ id: 'customer-1', name: 'Acme Foods', isActive: true }],
        }

        return Promise.resolve({
          ok: true,
          json: async () => responses[path],
        })
      }),
    )

    const wrapper = mount(DashboardView, {
      global: { stubs: { RouterLink: RouterLinkStub } },
    })
    await flushPromises()

    expect(wrapper.text()).toContain('Keep every load moving.')
    expect(wrapper.text()).toContain('RB-1002')
    expect(wrapper.text()).toContain('Acme Foods')
    expect(wrapper.text()).toContain('$3,200')
    expect(wrapper.text()).toContain('Ready for assignment')
  })

  it('offers a retry when operations data cannot load', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('Network unavailable')))

    const wrapper = mount(DashboardView, {
      global: { stubs: { RouterLink: RouterLinkStub } },
    })
    await flushPromises()

    expect(wrapper.get('[role="alert"]').text()).toContain('Operations data is unavailable')
    expect(wrapper.get('[role="alert"] button').text()).toBe('Try again')
  })
})
