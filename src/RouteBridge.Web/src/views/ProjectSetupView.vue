<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { getSystemHealth } from '../services/systemHealth'

type ConnectionState = 'checking' | 'connected' | 'unavailable'

const connectionState = ref<ConnectionState>('checking')
const controller = new AbortController()

const statusLabel = computed(() => {
  const labels: Record<ConnectionState, string> = {
    checking: 'Checking services',
    connected: 'All systems connected',
    unavailable: 'Services unavailable',
  }

  return labels[connectionState.value]
})

onMounted(async () => {
  try {
    const health = await getSystemHealth(controller.signal)
    connectionState.value = health.status === 'healthy' ? 'connected' : 'unavailable'
  } catch {
    if (!controller.signal.aborted) {
      connectionState.value = 'unavailable'
    }
  }
})

onBeforeUnmount(() => controller.abort())
</script>

<template>
  <main class="setup-page">
    <section class="setup-card">
      <div>
        <p class="eyebrow">RouteBridge</p>
        <h1>Freight operations, connected.</h1>
        <p class="summary">
          The transportation management workspace is ready for its first shipment workflow.
        </p>
      </div>

      <div class="system-status" :data-state="connectionState" role="status" aria-live="polite">
        <span class="status-indicator" aria-hidden="true"></span>
        <div>
          <strong>{{ statusLabel }}</strong>
          <span>Web application · API · SQL Server</span>
        </div>
      </div>

      <dl class="milestones">
        <div>
          <dt>Foundation</dt>
          <dd>.NET 10 + Vue 3</dd>
        </div>
        <div>
          <dt>Next milestone</dt>
          <dd>Shipment domain model</dd>
        </div>
      </dl>
    </section>
  </main>
</template>
