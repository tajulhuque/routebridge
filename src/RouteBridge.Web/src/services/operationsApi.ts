import { getJson } from './apiClient'

export type Dashboard = {
  totalShipments: number
  shipmentsByStatus: Record<string, number>
  readyForAssignment: number
  deliveredMissingPod: number
  readyToInvoice: number
}

export type ShipmentSummary = {
  id: string
  referenceNumber: string
  customerId: string | null
  equipmentType: number
  status: number
  customerCharge: number
  carrierPay: number
  stopCount: number
}

export type Customer = {
  id: string
  name: string
  isActive: boolean
}

export async function getDashboard(signal?: AbortSignal) {
  return getJson<Dashboard>('/api/dashboard', signal)
}

export async function getShipments(signal?: AbortSignal) {
  return getJson<ShipmentSummary[]>('/api/shipments', signal)
}

export async function getCustomers(signal?: AbortSignal) {
  return getJson<Customer[]>('/api/customers', signal)
}
