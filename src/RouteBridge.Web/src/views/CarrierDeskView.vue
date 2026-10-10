<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import {
  changeAssignment,
  getCarrierEligibility,
  getShipment,
  getShipments,
  tenderCarrier,
  type CarrierEligibility,
  type PagedResult,
  type ShipmentDetail,
  type ShipmentSummary,
} from '../services/operationsApi'
import { equipmentNames, shipmentStatusNames } from '../shipments/shipmentPresentation'

const shipments = ref<ShipmentSummary[]>([])
const selectedId = ref('')
const detail = ref<ShipmentDetail | null>(null)
const candidates = ref<CarrierEligibility[]>([])
const businessDate = ref(new Date().toISOString().slice(0, 10))
const loading = ref(true)
const working = ref(false)
const error = ref<string | null>(null)

const selected = computed(() => shipments.value.find((item) => item.id === selectedId.value))
const currentAssignment = computed(() =>
  detail.value?.assignments.find((assignment) => assignment.status === 0 || assignment.status === 1),
)

const reasonLabels: Record<string, string> = {
  CarrierInactive: 'Carrier account is inactive',
  InsuranceExpired: 'Insurance is expired for this business date',
  EquipmentNotSupported: 'Required equipment is not supported',
}

async function loadQueue() {
  loading.value = true
  error.value = null
  try {
    const results = await Promise.all([
      getShipments({ status: 1, pageSize: 100 }),
      getShipments({ status: 2, pageSize: 100 }),
    ]) as [PagedResult<ShipmentSummary>, PagedResult<ShipmentSummary>]
    shipments.value = results.flatMap((result) => result.items)
    const firstShipment = shipments.value[0]
    if (!selectedId.value && firstShipment) await selectShipment(firstShipment.id)
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Carrier desk is unavailable.'
  } finally {
    loading.value = false
  }
}

async function selectShipment(id: string) {
  selectedId.value = id
  detail.value = null
  await loadEligibility()
}

async function loadEligibility() {
  if (!selectedId.value) return
  working.value = true
  error.value = null
  try {
    const [eligibility, shipment] = await Promise.all([
      getCarrierEligibility(selectedId.value, businessDate.value),
      getShipment(selectedId.value),
    ])
    candidates.value = eligibility
    detail.value = shipment
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Eligibility could not be evaluated.'
  } finally {
    working.value = false
  }
}

async function tender(carrierId: string) {
  await perform(() => tenderCarrier(selectedId.value, carrierId, businessDate.value))
}

async function assignmentAction(action: 'accept' | 'reject' | 'cancel') {
  if (!currentAssignment.value) return
  await perform(() => changeAssignment(selectedId.value, currentAssignment.value!.id, action))
}

async function perform(operation: () => Promise<ShipmentDetail>) {
  working.value = true
  error.value = null
  try {
    detail.value = await operation()
    await loadQueue()
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'The assignment could not be changed.'
  } finally {
    working.value = false
  }
}

onMounted(loadQueue)
</script>

<template>
  <main class="page carrier-page">
    <header class="page-heading">
      <div>
        <p class="eyebrow">Capacity desk</p>
        <h1>Carrier assignment</h1>
        <p class="page-summary">Evaluate eligibility, tender loads, and record carrier responses.</p>
      </div>
      <label class="business-date">
        <span>Business date</span>
        <input v-model="businessDate" type="date" @change="loadEligibility" />
      </label>
    </header>

    <div v-if="error" class="notice notice-error" role="alert">{{ error }}</div>
    <div v-if="loading" class="loading-list" aria-label="Loading carrier desk"><span v-for="i in 4" :key="i"></span></div>
    <div v-else-if="shipments.length === 0" class="panel empty-state">
      <strong>No loads need carrier attention</strong>
      <span>Ready and assigned shipments will appear here.</span>
    </div>
    <div v-else class="carrier-layout">
      <aside class="panel assignment-queue">
        <h2>Assignment queue</h2>
        <button
          v-for="shipment in shipments"
          :key="shipment.id"
          type="button"
          :class="{ active: selectedId === shipment.id }"
          @click="selectShipment(shipment.id)"
        >
          <strong>{{ shipment.referenceNumber }}</strong>
          <span>{{ equipmentNames[shipment.equipmentType] }} · {{ shipmentStatusNames[shipment.status] }}</span>
        </button>
      </aside>

      <section class="panel carrier-candidates">
        <header>
          <div>
            <p class="eyebrow">{{ selected?.referenceNumber }}</p>
            <h2>Carrier candidates</h2>
          </div>
          <span v-if="working" class="working-label">Updating…</span>
        </header>

        <div v-if="currentAssignment" class="current-tender">
          <div>
            <strong>{{ currentAssignment.status === 0 ? 'Tender awaiting response' : 'Carrier accepted' }}</strong>
            <span>{{ candidates.find((item) => item.carrierId === currentAssignment?.carrierId)?.carrierName }}</span>
          </div>
          <div class="assignment-actions">
            <template v-if="currentAssignment.status === 0">
              <button class="button button-primary" :disabled="working" @click="assignmentAction('accept')">Accept</button>
              <button class="button button-secondary" :disabled="working" @click="assignmentAction('reject')">Reject</button>
            </template>
            <button class="text-button" :disabled="working" @click="assignmentAction('cancel')">Cancel assignment</button>
          </div>
        </div>

        <article v-for="carrier in candidates" :key="carrier.carrierId" class="carrier-row">
          <div>
            <strong>{{ carrier.carrierName }}</strong>
            <span>{{ carrier.motorCarrierNumber ?? 'MC number unavailable' }} · Insurance {{ carrier.insuranceExpirationDate }}</span>
            <ul v-if="carrier.reasonCodes.length">
              <li v-for="reason in carrier.reasonCodes" :key="reason">{{ reasonLabels[reason] ?? reason }}</li>
            </ul>
            <small v-else>Eligible for {{ equipmentNames[selected?.equipmentType ?? 0] }}</small>
          </div>
          <button
            class="button"
            :class="carrier.isEligible ? 'button-primary' : 'button-secondary'"
            :disabled="working || !carrier.isEligible || Boolean(currentAssignment)"
            @click="tender(carrier.carrierId)"
          >
            {{ carrier.isEligible ? 'Tender load' : 'Ineligible' }}
          </button>
        </article>
      </section>
    </div>
  </main>
</template>
