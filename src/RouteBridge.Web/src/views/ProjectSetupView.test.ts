import { flushPromises, mount } from '@vue/test-utils'
import { afterEach, describe, expect, it, vi } from 'vitest'
import ProjectSetupView from './ProjectSetupView.vue'

describe('ProjectSetupView', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows a connected state when the application services are healthy', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: true,
        json: async () => ({
          status: 'healthy',
          checks: [{ name: 'sqlserver', status: 'healthy' }],
        }),
      }),
    )

    const wrapper = mount(ProjectSetupView)
    await flushPromises()

    expect(wrapper.get('[role="status"]').text()).toContain('All systems connected')
  })

  it('shows an unavailable state when the health request fails', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('Network unavailable')))

    const wrapper = mount(ProjectSetupView)
    await flushPromises()

    expect(wrapper.get('[role="status"]').text()).toContain('Services unavailable')
  })
})
