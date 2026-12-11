export const sessionKey = 'libraryhub.session'

export async function api(path, { method = 'GET', body, token = sessionStorage.getItem(sessionKey), signal } = {}) {
  const headers = {}
  if (token) headers.Authorization = `Bearer ${token}`
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  let response
  try {
    response = await fetch(`/api${path}`, {
      method, headers, body: body === undefined ? undefined : JSON.stringify(body), signal,
    })
  } catch (error) {
    if (error.name === 'AbortError') throw error
    throw new Error('Could not connect to LibraryHub. Check that the API is running.', { cause: error })
  }

  const data = response.status === 204 || !response.headers.get('content-type')?.includes('json')
    ? null : await response.json()
  if (!response.ok) {
    if (response.status === 401 && token === sessionStorage.getItem(sessionKey) && token) {
      window.dispatchEvent(new Event('libraryhub:expired'))
    }
    const validation = Object.values(data?.errors ?? {}).flat().join(' ')
    throw new Error(validation || data?.message || ({
      401: 'Your session has ended. Please sign in again.',
      403: 'You do not have permission to perform this action.',
      404: 'The requested record could not be found.',
    })[response.status] || `Request failed (${response.status}).`)
  }
  return data
}

export const messageOf = error => error.message || 'An unexpected error occurred.'

export function requestValues(fields, values) {
  return Object.fromEntries(fields.map(field => {
    const value = values[field.key]
    const key = field.key.replace(/_([a-z])/g, (_, letter) => letter.toUpperCase())
    if (field.type === 'checkbox') return [key, Boolean(value)]
    if (field.type === 'password') return [key, value]
    if (value === '' || value == null) return [key, null]
    return [key, ['number', 'select'].includes(field.type) ? Number(value) : value]
  }))
}
