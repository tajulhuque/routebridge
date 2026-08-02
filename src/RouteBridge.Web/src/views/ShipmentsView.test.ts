import { flushPromises, mount } from '@vue/test-utils'
import { afterEach, describe, expect, it, vi } from 'vitest'
import ShipmentsView from './ShipmentsView.vue'

const RouterLinkStub = { template: '<a><slot /></a>' }

describe('ShipmentsView', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('renders shipments and sends search and status filters to the API', async () => {
    const fetchMock = vi.fn().mockImplementation((path: string) => {
      if (path === '/api/customers') {
        return Promise.resolve({
          ok: true,
          json: async () => [{ id: 'customer-1', name: 'Acme Foods', isActive: true }],
        })
      }
      return Promise.resolve({
        ok: true,
        json: async () => ({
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
          pageSize: 10,
          totalCount: 1,
          totalPages: 1,
        }),
      })
    })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(ShipmentsView, {
      global: { stubs: { RouterLink: RouterLinkStub } },
    })
    await flushPromises()

    expect(wrapper.text()).toContain('RB-1002')
    expect(wrapper.text()).toContain('Acme Foods')

    await wrapper.get('#shipment-search').setValue('1002')
    await wrapper.get('.select-filter select').setValue('1')
    await flushPromises()

    expect(fetchMock).toHaveBeenCalledWith(
      expect.stringContaining('search=1002'),
      expect.any(Object),
    )
    expect(fetchMock).toHaveBeenCalledWith(
      expect.stringContaining('status=1'),
      expect.any(Object),
    )
  })
})
