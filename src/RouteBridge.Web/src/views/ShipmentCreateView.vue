<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ApiError } from '../services/apiClient'
import { createShipment, getCustomers, type CreateStop, type Customer } from '../services/operationsApi'
import { equipmentNames } from '../shipments/shipmentPresentation'

type StopForm = {
  key: number
  type: number
  scheduledLocal: string
}

const router = useRouter()
const customers = ref<Customer[]>([])
const loadingCustomers = ref(true)
const submitting = ref(false)
const submitError = ref<string | null>(null)
const errors = reactive<Record<string, string>>({})
const controller = new AbortController()
let nextStopKey = 3

const form = reactive({
  referenceNumber: '',
  customerId: '',
  equipmentType: 0,
  customerCharge: 0,
  carrierPay: 0,
  stops: [
    { key: 1, type: 0, scheduledLocal: '' },
    { key: 2, type: 1, scheduledLocal: '' },
  ] as StopForm[],
})

const margin = computed(() => form.customerCharge - form.carrierPay)

function addStop() {
  form.stops.push({ key: nextStopKey++, type: 1, scheduledLocal: '' })
}

function removeStop(index: number) {
  form.stops.splice(index, 1)
}

function validate(readyForAssignment: boolean) {
  Object.keys(errors).forEach((key) => delete errors[key])
  if (!form.referenceNumber.trim()) errors.referenceNumber = 'Reference number is required.'
  if (form.referenceNumber.trim().length > 30) errors.referenceNumber = 'Use 30 characters or fewer.'
  if (!form.customerId) errors.customerId = 'Choose a customer.'
  if (form.customerCharge < 0) errors.customerCharge = 'Customer charge cannot be negative.'
  if (form.carrierPay < 0) errors.carrierPay = 'Carrier pay cannot be negative.'

  form.stops.forEach((stop, index) => {
    if (!stop.scheduledLocal) errors[`stop-${index}`] = 'Choose a scheduled date and time.'
    if (
      index > 0 &&
      stop.scheduledLocal &&
      form.stops[index - 1]?.scheduledLocal &&
      stop.scheduledLocal < form.stops[index - 1]!.scheduledLocal
    ) {
      errors[`stop-${index}`] = 'Stops must remain in schedule order.'
    }
  })

  if (readyForAssignment) {
    const firstPickup = form.stops.find((stop) => stop.type === 0)
    const firstDelivery = form.stops.find((stop) => stop.type === 1)
    if (!firstPickup) {
      errors.stops = 'A pickup stop is required before assignment.'
    } else if (!firstDelivery) {
      errors.stops = 'A delivery stop is required before assignment.'
    } else if (
      firstPickup.scheduledLocal &&
      firstDelivery.scheduledLocal &&
      firstDelivery.scheduledLocal <= firstPickup.scheduledLocal
    ) {
      errors.stops = 'The first delivery must be scheduled after the first pickup.'
    }
  }

  return Object.keys(errors).length === 0
}

async function submit(readyForAssignment: boolean) {
  submitError.value = null
  if (!validate(readyForAssignment)) return

  submitting.value = true
  try {
    const stops: CreateStop[] = form.stops.map((stop) => ({
      type: stop.type,
      scheduledUtc: new Date(stop.scheduledLocal).toISOString(),
    }))
    await createShipment(
      {
        referenceNumber: form.referenceNumber.trim(),
        customerId: form.customerId,
        equipmentType: form.equipmentType,
        customerCharge: form.customerCharge,
        carrierPay: form.carrierPay,
        stops,
        readyForAssignment,
      },
      controller.signal,
    )
    await router.push('/shipments')
  } catch (reason) {
    if (reason instanceof ApiError) {
      submitError.value =
        Object.values(reason.errors).flat()[0] ?? reason.message
    } else if (!controller.signal.aborted) {
      submitError.value = reason instanceof Error ? reason.message : 'The shipment could not be saved.'
    }
  } finally {
    if (!controller.signal.aborted) submitting.value = false
  }
}

onMounted(async () => {
  try {
    customers.value = (await getCustomers(controller.signal)).filter((customer) => customer.isActive)
  } catch {
    submitError.value = 'Customers could not be loaded. Try refreshing this page.'
  } finally {
    loadingCustomers.value = false
  }
})

onBeforeUnmount(() => controller.abort())
</script>

<template>
  <main class="page create-page">
    <header class="create-heading">
      <div>
        <RouterLink class="back-link" to="/shipments">← Shipments</RouterLink>
        <p class="eyebrow">New load</p>
        <h1>Create shipment</h1>
        <p class="page-summary">Build the commercial details and ordered stop plan.</p>
      </div>
      <div class="form-actions form-actions-top">
        <button
          class="button button-secondary"
          type="button"
          :disabled="submitting"
          @click="submit(false)"
        >
          Save draft
        </button>
        <button
          class="button button-primary"
          type="button"
          :disabled="submitting"
          @click="submit(true)"
        >
          {{ submitting ? 'Saving…' : 'Save & ready' }}
        </button>
      </div>
    </header>

    <div v-if="submitError" class="notice notice-error form-notice" role="alert">
      <strong>{{ submitError }}</strong>
    </div>

    <form class="create-grid" @submit.prevent="submit(false)">
      <div class="form-stack">
        <section class="panel form-section">
          <div class="form-section-heading">
            <span>01</span>
            <div><h2>Load details</h2><p>Customer, equipment, and identifying information.</p></div>
          </div>
          <div class="field-grid">
            <label class="field">
              <span>Reference number</span>
              <input
                v-model="form.referenceNumber"
                maxlength="30"
                placeholder="RB-1048"
                :aria-invalid="Boolean(errors.referenceNumber)"
              />
              <small v-if="errors.referenceNumber" class="field-error">{{ errors.referenceNumber }}</small>
            </label>
            <label class="field">
              <span>Customer</span>
              <select v-model="form.customerId" :disabled="loadingCustomers" :aria-invalid="Boolean(errors.customerId)">
                <option value="">{{ loadingCustomers ? 'Loading customers…' : 'Choose customer' }}</option>
                <option v-for="customer in customers" :key="customer.id" :value="customer.id">
                  {{ customer.name }}
                </option>
              </select>
              <small v-if="errors.customerId" class="field-error">{{ errors.customerId }}</small>
            </label>
            <label class="field">
              <span>Equipment</span>
              <select v-model.number="form.equipmentType">
                <option v-for="(name, value) in equipmentNames" :key="name" :value="value">
                  {{ name }}
                </option>
              </select>
            </label>
          </div>
        </section>

        <section class="panel form-section">
          <div class="form-section-heading">
            <span>02</span>
            <div><h2>Commercial terms</h2><p>Base customer revenue and carrier cost.</p></div>
          </div>
          <div class="field-grid field-grid-money">
            <label class="field money-field">
              <span>Customer charge</span>
              <div><b>$</b><input v-model.number="form.customerCharge" type="number" min="0" step="0.01" /></div>
              <small v-if="errors.customerCharge" class="field-error">{{ errors.customerCharge }}</small>
            </label>
            <label class="field money-field">
              <span>Carrier pay</span>
              <div><b>$</b><input v-model.number="form.carrierPay" type="number" min="0" step="0.01" /></div>
              <small v-if="errors.carrierPay" class="field-error">{{ errors.carrierPay }}</small>
            </label>
            <div class="margin-card">
              <span>Planned margin</span>
              <strong>${{ margin.toLocaleString('en-US') }}</strong>
            </div>
          </div>
        </section>

        <section class="panel form-section stop-section">
          <div class="form-section-heading">
            <span>03</span>
            <div><h2>Stop plan</h2><p>Stops execute in this exact order.</p></div>
            <button class="button button-secondary add-stop" type="button" @click="addStop">+ Add stop</button>
          </div>
          <small v-if="errors.stops" class="field-error stop-error">{{ errors.stops }}</small>
          <div class="stop-editor">
            <article v-for="(stop, index) in form.stops" :key="stop.key" class="stop-card">
              <div class="stop-sequence"><span>{{ index + 1 }}</span><i v-if="index < form.stops.length - 1"></i></div>
              <div class="stop-fields">
                <label class="field">
                  <span>Stop type</span>
                  <select v-model.number="stop.type">
                    <option :value="0">Pickup</option>
                    <option :value="1">Delivery</option>
                  </select>
                </label>
                <label class="field">
                  <span>Scheduled date & time</span>
                  <input
                    v-model="stop.scheduledLocal"
                    type="datetime-local"
                    :aria-invalid="Boolean(errors[`stop-${index}`])"
                  />
                  <small v-if="errors[`stop-${index}`]" class="field-error">
                    {{ errors[`stop-${index}`] }}
                  </small>
                </label>
                <button
                  class="remove-stop"
                  type="button"
                  :disabled="form.stops.length === 1"
                  :aria-label="`Remove stop ${index + 1}`"
                  @click="removeStop(index)"
                >
                  ×
                </button>
              </div>
            </article>
          </div>
        </section>
      </div>

      <aside class="form-help">
        <div class="dispatch-note">
          <span class="note-rule"></span>
          <p class="section-kicker">Planning check</p>
          <h2>Ready means tenderable.</h2>
          <p>
            A ready shipment needs at least one pickup, one delivery, and a schedule that moves forward.
          </p>
        </div>
      </aside>
    </form>
  </main>
</template>
