import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import App from './App.vue'

describe('App', () => {
  it('opens and closes responsive navigation', async () => {
    const wrapper = mount(App, {
      global: {
        stubs: {
          RouterLink: { template: '<a><slot /></a>' },
          RouterView: true,
        },
      },
    })

    const menuButton = wrapper.get('.menu-button')
    expect(menuButton.attributes('aria-expanded')).toBe('false')

    await menuButton.trigger('click')
    expect(menuButton.attributes('aria-expanded')).toBe('true')
    expect(wrapper.get('.sidebar').attributes('data-open')).toBe('true')

    await wrapper.get('.nav-scrim').trigger('click')
    expect(menuButton.attributes('aria-expanded')).toBe('false')
  })
})
