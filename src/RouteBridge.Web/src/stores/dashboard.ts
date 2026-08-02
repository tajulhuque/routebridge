import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import {
  getCustomers,
  getDashboard,
  getShipments,
  type Customer,
  type Dashboard,
  type ShipmentSummary,
} from '../services/operationsApi'

export const useDashboardStore = defineStore('dashboard', () => {
  const dashboard = ref<Dashboard | null>(null)
  const shipments = ref<ShipmentSummary[]>([])
  const customers = ref<Customer[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)
  const lastUpdated = ref<Date | null>(null)

  const customerNames = computed(
    () => new Map(customers.value.map((customer) => [customer.id, customer.name])),
  )

  async function load(signal?: AbortSignal) {
    loading.value = true
    error.value = null

    try {
      const [dashboardResult, shipmentResult, customerResult] = await Promise.all([
        getDashboard(signal),
        getShipments({}, signal),
        getCustomers(signal),
      ])
      dashboard.value = dashboardResult
      shipments.value = shipmentResult.items
      customers.value = customerResult
      lastUpdated.value = new Date()
    } catch (reason) {
      if (!signal?.aborted) {
        error.value =
          reason instanceof Error ? reason.message : 'RouteBridge services are unavailable.'
      }
    } finally {
      if (!signal?.aborted) {
        loading.value = false
      }
    }
  }

  return {
    dashboard,
    shipments,
    customerNames,
    loading,
    error,
    lastUpdated,
    load,
  }
})
