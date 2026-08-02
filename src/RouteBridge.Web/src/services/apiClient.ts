export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
    public readonly errors: Record<string, string[]> = {},
  ) {
    super(message)
    this.name = 'ApiError'
  }
}

async function parseError(response: Response) {
  try {
    const problem = (await response.json()) as {
      detail?: string
      errors?: Record<string, string[]>
    }
    return new ApiError(
      problem.detail ?? `Request failed with status ${response.status}.`,
      response.status,
      problem.errors ?? {},
    )
  } catch {
    return new ApiError(`Request failed with status ${response.status}.`, response.status)
  }
}

export async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(path, {
    headers: { Accept: 'application/json' },
    signal,
  })

  if (!response.ok) {
    throw await parseError(response)
  }

  return response.json() as Promise<T>
}

export async function postJson<TRequest, TResponse>(
  path: string,
  body: TRequest,
  signal?: AbortSignal,
): Promise<TResponse> {
  const response = await fetch(path, {
    method: 'POST',
    headers: {
      Accept: 'application/json',
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(body),
    signal,
  })

  if (!response.ok) {
    throw await parseError(response)
  }

  return response.json() as Promise<TResponse>
}
