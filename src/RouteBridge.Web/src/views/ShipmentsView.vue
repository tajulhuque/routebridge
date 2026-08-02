<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { getCustomers, getShipments, type Customer, type PagedResult, type ShipmentSummary } from '../services/operationsApi'
import { equipmentNames, formatMoney, shipmentStatusNames } from '../shipments/shipmentPresentation'

const shipments = ref<PagedResult<ShipmentSummary> | null>(null)
const customers = ref<Customer[]>([])
const search = ref('')
const status = ref('')
const loading = ref(true)
const error = ref<string | null>(null)
const controller = new AbortController()
const pageSize = 10

const customerNames = computed(
  () => new Map(customers.value.map((customer) => [customer.id, customer.name])),
)

async function load(page = 1) {
  loading.value = true
  error.value = null
  try {
    const [shipmentResult, customerResult] = await Promise.all([
      getShipments(
        {
          search: search.value.trim() || undefined,
          status: status.value === '' ? null : Number(status.value),
          page,
          pageSize,
        },
        controller.signal,
      ),
      customers.value.length === 0
        ? getCustomers(controller.signal)
        : Promise.resolve(customers.value),
    ])
    shipments.value = shipmentResult
    customers.value = customerResult
  } catch (reason) {
    if (!controller.signal.aborted) {
      error.value = reason instanceof Error ? reason.message : 'Shipments are unavailable.'
    }
  } finally {
    if (!controller.signal.aborted) loading.value = false
  }
}

function clearFilters() {
  search.value = ''
  status.value = ''
  void load()
}

onMounted(() => load())
onBeforeUnmount(() => controller.abort())
</script>

<template>
  <main class="page shipments-page">
    <header class="page-heading">
      <div>
        <p class="eyebrow">Load board</p>
        <h1>Shipments</h1>
        <p class="page-summary">Plan, find, and monitor every customer load.</p>
      </div>
      <RouterLink class="button button-primary" to="/shipments/new">
        <span aria-hidden="true">+</span>
        New shipment
      </RouterLink>
    </header>

    <section class="filter-bar" aria-label="Shipment filters">
      <form class="search-box" @submit.prevent="load()">
        <label class="sr-only" for="shipment-search">Search reference number</label>
        <span aria-hidden="true">⌕</span>
        <input
          id="shipment-search"
          v-model="search"
          type="search"
          placeholder="Search reference number"
        />
        <button class="button button-secondary" type="submit">Search</button>
      </form>
      <label class="select-filter">
        <span>Status</span>
        <select v-model="status" @change="load()">
          <option value="">All statuses</option>
          <option v-for="(name, value) in shipmentStatusNames" :key="name" :value="value">
            {{ name }}
          </option>
        </select>
      </label>
    </section>

    <section class="panel board-panel">
      <div class="board-summary">
        <span>
          <strong>{{ shipments?.totalCount ?? 0 }}</strong>
          {{ shipments?.totalCount === 1 ? 'shipment' : 'shipments' }}
        </span>
        <button v-if="search || status" class="text-button" type="button" @click="clearFilters">
          Clear filters
        </button>
      </div>

      <div v-if="error" class="notice notice-error board-notice" role="alert">
        <div>
          <strong>Could not load shipments</strong>
          <span>{{ error }}</span>
        </div>
        <button class="button button-light" type="button" @click="load()">Try again</button>
      </div>

      <div v-else-if="loading" class="loading-list" aria-label="Loading shipments">
        <span v-for="index in 6" :key="index"></span>
      </div>

      <div v-else-if="shipments?.items.length === 0" class="empty-state board-empty">
        <span class="empty-mark" aria-hidden="true">RB</span>
        <strong>No shipments match this view</strong>
        <span>Try different filters or create a new shipment.</span>
        <button v-if="search || status" class="button button-secondary" type="button" @click="clearFilters">
          Clear filters
        </button>
      </div>

      <div v-else class="table-wrap">
        <table class="shipment-table">
          <thead>
            <tr>
              <th>Reference</th>
              <th>Customer</th>
              <th>Equipment</th>
              <th>Stops</th>
              <th>Customer charge</th>
              <th>Status</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="shipment in shipments?.items" :key="shipment.id">
              <td>
                <strong>{{ shipment.referenceNumber }}</strong>
                <small>{{ shipment.id.slice(0, 8) }}</small>
              </td>
              <td>{{ customerNames.get(shipment.customerId ?? '') ?? 'Customer' }}</td>
              <td>{{ equipmentNames[shipment.equipmentType] }}</td>
              <td>{{ shipment.stopCount }}</td>
              <td>{{ formatMoney(shipment.customerCharge) }}</td>
              <td>
                <span class="status-badge" :data-status="shipment.status">
                  {{ shipmentStatusNames[shipment.status] }}
                </span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <footer v-if="shipments && shipments.totalPages > 1" class="pagination">
        <span>Page {{ shipments.page }} of {{ shipments.totalPages }}</span>
        <div>
          <button
            class="button button-secondary"
            type="button"
            :disabled="shipments.page <= 1"
            @click="load(shipments.page - 1)"
          >
            Previous
          </button>
          <button
            class="button button-secondary"
            type="button"
            :disabled="shipments.page >= shipments.totalPages"
            @click="load(shipments.page + 1)"
          >
            Next
          </button>
        </div>
      </footer>
    </section>
  </main>
</template>
