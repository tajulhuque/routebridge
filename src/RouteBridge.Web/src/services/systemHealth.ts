export type SystemHealth = {
  status: string
  checks: Array<{
    name: string
    status: string
  }>
}
export async function getSystemHealth(signal?: AbortSignal): Promise<SystemHealth> {
  const response = await fetch('/health', {
    headers: {
      Accept: 'application/json',
    },
    signal,
  })

  if (!response.ok) {
    throw new Error(`Health check failed with status ${response.status}.`)
  }

  return response.json() as Promise<SystemHealth>
}
