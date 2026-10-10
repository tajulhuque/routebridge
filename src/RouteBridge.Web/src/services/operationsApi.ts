import { getJson, postJson } from './apiClient'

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

export type PagedResult<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export type ShipmentListFilters = {
  search?: string
  status?: number | null
  page?: number
  pageSize?: number
}

export type CreateStop = {
  type: number
  scheduledUtc: string
}

export type CreateShipment = {
  referenceNumber: string
  customerId: string
  equipmentType: number
  customerCharge: number
  carrierPay: number
  stops: CreateStop[]
  readyForAssignment: boolean
}

export type ShipmentDetail = ShipmentSummary & {
  invoiceableAmount: number
  stops: Array<CreateStop & { id: string; sequence: number; status: number }>
  charges: unknown[]
  assignments: CarrierAssignment[]
}

export type CarrierAssignment = {
  id: string
  carrierId: string
  status: number
  tenderedAtUtc: string
  closedAtUtc: string | null
}

export type CarrierEligibility = {
  carrierId: string
  carrierName: string
  motorCarrierNumber: string | null
  insuranceExpirationDate: string
  isEligible: boolean
  reasonCodes: string[]
}

export type Customer = {
  id: string
  name: string
  isActive: boolean
}

export async function getDashboard(signal?: AbortSignal) {
  return getJson<Dashboard>('/api/dashboard', signal)
}

export async function getShipments(filters: ShipmentListFilters = {}, signal?: AbortSignal) {
  const parameters = new URLSearchParams()
  if (filters.search) parameters.set('search', filters.search)
  if (filters.status !== null && filters.status !== undefined) {
    parameters.set('status', filters.status.toString())
  }
  if (filters.page) parameters.set('page', filters.page.toString())
  if (filters.pageSize) parameters.set('pageSize', filters.pageSize.toString())
  const query = parameters.size > 0 ? `?${parameters}` : ''
  return getJson<PagedResult<ShipmentSummary>>(`/api/shipments${query}`, signal)
}

export async function getCustomers(signal?: AbortSignal) {
  return getJson<Customer[]>('/api/customers', signal)
}

export async function getShipment(id: string, signal?: AbortSignal) {
  return getJson<ShipmentDetail>(`/api/shipments/${id}`, signal)
}

export async function createShipment(request: CreateShipment, signal?: AbortSignal) {
  return postJson<CreateShipment, ShipmentDetail>('/api/shipments', request, signal)
}

export async function getCarrierEligibility(
  shipmentId: string,
  businessDate: string,
  signal?: AbortSignal,
) {
  return getJson<CarrierEligibility[]>(
    `/api/shipments/${shipmentId}/carrier-eligibility?businessDate=${businessDate}`,
    signal,
  )
}

export async function tenderCarrier(
  shipmentId: string,
  carrierId: string,
  businessDate: string,
) {
  return postJson<{ carrierId: string; businessDate: string }, ShipmentDetail>(
    `/api/shipments/${shipmentId}/assignments`,
    { carrierId, businessDate },
  )
}

export async function changeAssignment(
  shipmentId: string,
  assignmentId: string,
  action: 'accept' | 'reject' | 'cancel',
) {
  return postJson<Record<string, never>, ShipmentDetail>(
    `/api/shipments/${shipmentId}/assignments/${assignmentId}/actions/${action}`,
    {},
  )
}
