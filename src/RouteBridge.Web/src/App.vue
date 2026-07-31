<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink, RouterView } from 'vue-router'

const menuOpen = ref(false)

const closeMenu = () => {
  menuOpen.value = false
}
</script>

<template>
  <div class="app-shell">
    <header class="mobile-header">
      <RouterLink class="brand brand-mobile" to="/" @click="closeMenu">
        <span class="brand-mark" aria-hidden="true">RB</span>
        <strong>RouteBridge</strong>
      </RouterLink>
      <button
        class="menu-button"
        type="button"
        :aria-expanded="menuOpen"
        aria-controls="primary-navigation"
        aria-label="Toggle navigation"
        @click="menuOpen = !menuOpen"
      >
        <span></span><span></span><span></span>
      </button>
    </header>

    <aside id="primary-navigation" class="sidebar" :data-open="menuOpen">
      <RouterLink class="brand" to="/" @click="closeMenu">
        <span class="brand-mark" aria-hidden="true">RB</span>
        <span><strong>RouteBridge</strong><small>Freight operations</small></span>
      </RouterLink>

      <nav aria-label="Primary navigation">
        <p>Workspace</p>
        <RouterLink to="/" @click="closeMenu"><span aria-hidden="true">⌂</span>Dashboard</RouterLink>
        <RouterLink to="/shipments" @click="closeMenu"><span aria-hidden="true">▤</span>Shipments</RouterLink>
        <RouterLink to="/carriers" @click="closeMenu"><span aria-hidden="true">◫</span>Carriers</RouterLink>
        <RouterLink to="/billing" @click="closeMenu"><span aria-hidden="true">$</span>Billing</RouterLink>
      </nav>

      <div class="sidebar-footer">
        <div class="environment-chip"><i></i> Demo workspace</div>
        <div class="user-card">
          <span class="avatar" aria-hidden="true">TH</span>
          <span><strong>Taj Huque</strong><small>Broker admin</small></span>
        </div>
      </div>
    </aside>

    <button
      v-if="menuOpen"
      class="nav-scrim"
      type="button"
      aria-label="Close navigation"
      @click="closeMenu"
    ></button>

    <div class="app-content">
      <RouterView />
    </div>
  </div>
</template>
