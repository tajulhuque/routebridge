import { flushPromises, mount } from '@vue/test-utils'
import { createMemoryHistory, createRouter } from 'vue-router'
import { afterEach, describe, expect, it, vi } from 'vitest'
import ShipmentCreateView from './ShipmentCreateView.vue'

function buildRouter() {
  return createRouter({
    history: createMemoryHistory(),
    routes: [
      { path: '/shipments/new', component: ShipmentCreateView },
      { path: '/shipments', component: { template: '<div>Shipments</div>' } },
    ],
  })
}

describe('ShipmentCreateView', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('shows inline errors before submitting an incomplete ready shipment', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: async () => [{ id: 'customer-1', name: 'Acme Foods', isActive: true }],
    })
    vi.stubGlobal('fetch', fetchMock)
    const router = buildRouter()
    await router.push('/shipments/new')
    await router.isReady()

    const wrapper = mount(ShipmentCreateView, { global: { plugins: [router] } })
    await flushPromises()
    await wrapper.get('.button-primary').trigger('click')

    expect(wrapper.text()).toContain('Reference number is required.')
    expect(wrapper.text()).toContain('Choose a customer.')
    expect(fetchMock).toHaveBeenCalledTimes(1)
  })

  it('creates a ready shipment with ordered pickup and delivery stops', async () => {
    const fetchMock = vi.fn().mockImplementation((path: string, options?: RequestInit) => {
      if (path === '/api/customers') {
        return Promise.resolve({
          ok: true,
          json: async () => [{ id: 'customer-1', name: 'Acme Foods', isActive: true }],
        })
      }
      return Promise.resolve({
        ok: true,
        json: async () => ({ id: 'shipment-1' }),
      })
    })
    vi.stubGlobal('fetch', fetchMock)
    const router = buildRouter()
    await router.push('/shipments/new')
    await router.isReady()

    const wrapper = mount(ShipmentCreateView, { global: { plugins: [router] } })
    await flushPromises()
    await wrapper.get('input[placeholder="RB-1048"]').setValue('RB-1048')
    await wrapper.get('.field select').setValue('customer-1')
    const dates = wrapper.findAll('input[type="datetime-local"]')
    await dates[0]!.setValue('2026-09-01T09:00')
    await dates[1]!.setValue('2026-09-02T15:00')
    await wrapper.get('.button-primary').trigger('click')
    await flushPromises()

    const createCall = fetchMock.mock.calls.find(([path]) => path === '/api/shipments')
    const submittedBody = JSON.parse(String(createCall?.[1]?.body)) as {
      referenceNumber: string
      customerId: string
      readyForAssignment: boolean
      stops: unknown[]
    }
    expect(submittedBody).toMatchObject({
      referenceNumber: 'RB-1048',
      customerId: 'customer-1',
      readyForAssignment: true,
    })
    expect(submittedBody.stops).toHaveLength(2)
    expect(router.currentRoute.value.path).toBe('/shipments')
  })
})
