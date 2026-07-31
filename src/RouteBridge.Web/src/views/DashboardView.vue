<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted } from 'vue'
import { useDashboardStore } from '../stores/dashboard'

const dashboardStore = useDashboardStore()
const controller = new AbortController()

const statusNames = [
  'Draft',
  'Ready for assignment',
  'Assigned',
  'In transit',
  'Delivered',
  'Ready to invoice',
  'Invoiced',
  'Cancelled',
]

const equipmentNames = ['Dry van', 'Refrigerated', 'Flatbed']

const recentShipments = computed(() => dashboardStore.shipments.slice(0, 5))

const formatMoney = (amount: number) =>
  new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency: 'USD',
    maximumFractionDigits: 0,
  }).format(amount)

const refresh = () => dashboardStore.load(controller.signal)

onMounted(refresh)
onBeforeUnmount(() => controller.abort())
</script>

<template>
  <main class="page dashboard-page">
    <header class="page-heading">
      <div>
        <p class="eyebrow">Thursday · Operations overview</p>
        <h1>Keep every load moving.</h1>
        <p class="page-summary">
          Today’s shipment picture, from planning through billing readiness.
        </p>
      </div>
      <button class="button button-secondary refresh-button" type="button" @click="refresh">
        <span aria-hidden="true">↻</span>
        Refresh
      </button>
    </header>

    <section v-if="dashboardStore.error" class="notice notice-error" role="alert">
      <div>
        <strong>Operations data is unavailable</strong>
        <span>Start the RouteBridge API, then try again.</span>
      </div>
      <button class="button button-light" type="button" @click="refresh">Try again</button>
    </section>

    <template v-else>
      <section class="metric-grid" aria-label="Shipment status summary">
        <article class="metric-card metric-primary">
          <span class="metric-label">Active board</span>
          <strong>{{ dashboardStore.loading ? '—' : dashboardStore.dashboard?.totalShipments }}</strong>
          <span>total shipments</span>
          <i aria-hidden="true"></i>
        </article>
        <article class="metric-card">
          <span class="metric-icon" aria-hidden="true">→</span>
          <span class="metric-label">Needs carrier</span>
          <strong>{{ dashboardStore.loading ? '—' : dashboardStore.dashboard?.readyForAssignment }}</strong>
          <span>ready for assignment</span>
        </article>
        <article class="metric-card">
          <span class="metric-icon warning" aria-hidden="true">!</span>
          <span class="metric-label">Missing paperwork</span>
          <strong>{{ dashboardStore.loading ? '—' : dashboardStore.dashboard?.deliveredMissingPod }}</strong>
          <span>delivered without POD</span>
        </article>
        <article class="metric-card">
          <span class="metric-icon success" aria-hidden="true">$</span>
          <span class="metric-label">Billing queue</span>
          <strong>{{ dashboardStore.loading ? '—' : dashboardStore.dashboard?.readyToInvoice }}</strong>
          <span>ready to invoice</span>
        </article>
      </section>

      <section class="dashboard-grid">
        <article class="panel shipment-panel">
          <div class="panel-heading">
            <div>
              <p class="section-kicker">Live board</p>
              <h2>Recent shipments</h2>
            </div>
            <RouterLink class="text-link" to="/shipments">View all <span>→</span></RouterLink>
          </div>

          <div v-if="dashboardStore.loading" class="loading-list" aria-label="Loading shipments">
            <span v-for="index in 4" :key="index"></span>
          </div>
          <div v-else-if="recentShipments.length === 0" class="empty-state">
            <strong>No shipments yet</strong>
            <span>Create the first load to get the board moving.</span>
          </div>
          <div v-else class="shipment-list">
            <article v-for="shipment in recentShipments" :key="shipment.id" class="shipment-row">
              <div class="shipment-reference">
                <span class="equipment-mark" aria-hidden="true"></span>
                <div>
                  <strong>{{ shipment.referenceNumber }}</strong>
                  <span>{{ dashboardStore.customerNames.get(shipment.customerId ?? '') ?? 'Customer' }}</span>
                </div>
              </div>
              <div class="shipment-detail hide-mobile">
                <span>Equipment</span>
                <strong>{{ equipmentNames[shipment.equipmentType] }}</strong>
              </div>
              <div class="shipment-detail hide-mobile">
                <span>Customer charge</span>
                <strong>{{ formatMoney(shipment.customerCharge) }}</strong>
              </div>
              <span class="status-badge" :data-status="shipment.status">
                {{ statusNames[shipment.status] }}
              </span>
            </article>
          </div>
        </article>

        <aside class="side-stack">
          <article class="panel action-panel">
            <p class="section-kicker">Dispatch focus</p>
            <h2>Next actions</h2>
            <RouterLink to="/shipments" class="action-row">
              <span class="action-number">{{ dashboardStore.dashboard?.readyForAssignment ?? 0 }}</span>
              <span><strong>Assign carriers</strong><small>Loads ready to tender</small></span>
              <b aria-hidden="true">→</b>
            </RouterLink>
            <RouterLink to="/billing" class="action-row">
              <span class="action-number">{{ dashboardStore.dashboard?.readyToInvoice ?? 0 }}</span>
              <span><strong>Prepare invoices</strong><small>Paperwork complete</small></span>
              <b aria-hidden="true">→</b>
            </RouterLink>
          </article>

          <article class="dispatch-note">
            <span class="note-rule"></span>
            <p class="section-kicker">Dispatcher note</p>
            <blockquote>“A clean plan at pickup makes for a quiet delivery.”</blockquote>
            <span>RouteBridge operating principle</span>
          </article>
        </aside>
      </section>
    </template>
  </main>
</template>
