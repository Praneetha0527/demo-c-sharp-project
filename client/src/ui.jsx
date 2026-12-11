import { useEffect, useId, useRef, useState } from 'react'
import { ChevronLeft, ChevronRight, Search, X } from 'lucide-react'
import { messageOf, requestValues } from './api'

export function Notice({ children, kind = 'error' }) {
  return children ? <p className={`notice ${kind}`} role={kind === 'error' ? 'alert' : 'status'}>{children}</p> : null
}

export function Loading() {
  return <div className="state" role="status">Loading…</div>
}

export function Modal({ title, close, children, busy = false }) {
  const ref = useRef(null)
  const label = useId()
  useEffect(() => {
    const dialog = ref.current
    dialog.showModal()
    return () => dialog.close()
  }, [])
  return <dialog ref={ref} aria-labelledby={label} onCancel={event => { event.preventDefault(); if (!busy) close() }}>
    <div className="modal-title"><h2 id={label}>{title}</h2>
      <button className="icon-button" aria-label="Close dialog" onClick={close} disabled={busy}><X size={20} /></button></div>
    {children}
  </dialog>
}

export function RecordForm({ title, fields, row, options = {}, close, save, submitLabel = 'Save changes' }) {
  const fieldPrefix = useId()
  const [values, setValues] = useState(() => Object.fromEntries(fields.map(field => [
    field.key, row?.[field.key] ?? (typeof field.initial === 'function' ? field.initial() : field.initial) ?? '',
  ])))
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const change = (key, value) => setValues(previous => ({ ...previous, [key]: value }))
  const submit = async event => {
    event.preventDefault()
    setBusy(true)
    setError('')
    try { await save(requestValues(fields, values)) }
    catch (failure) { setError(messageOf(failure)); setBusy(false) }
  }
  return <Modal title={title} close={close} busy={busy}>
    <form onSubmit={submit}>
      <fieldset disabled={busy} className="form-grid">
        {fields.map(({ key, label, type, options: optionKey, immutable, initial, ...attributes }) => {
          const value = values[key] ?? (typeof initial === "function" ? initial() : initial)
          const handle = event => change(key, event.target.value)
          const choices = options?.[optionKey] ?? []
          const labelId = `${fieldPrefix}-${key}`
          return <label className={type === 'textarea' ? 'wide' : type === 'checkbox' ? 'check' : ''} key={key}>
            {type === 'checkbox'
              ? <><input type="checkbox" checked={Boolean(value)} onChange={event => change(key, event.target.checked)} /> {label}</>
              : <><span id={labelId}>{label}</span>
                {type === 'textarea' ? <textarea aria-labelledby={labelId} {...attributes} value={value} onChange={handle} rows={3} />
                  : type === 'select' ? <select aria-labelledby={labelId} {...attributes} value={value} onChange={handle}>
                    <option value="">{attributes.required ? 'Select…' : 'None'}</option>
                    {choices.filter(choice => choice.active !== false || String(choice.id) === String(value))
                      .map(choice => <option key={choice.id} value={choice.id}>
                        {choice.label}{choice.active === false ? ' (inactive)' : ''}
                      </option>)}
                  </select> : <input aria-labelledby={labelId} {...attributes} type={type} value={value} onChange={handle}
                    readOnly={Boolean(row && immutable)} autoComplete={type === 'password' ? 'new-password' : undefined} />}
              </>}
          </label>
        })}
      </fieldset>
      <Notice>{error}</Notice>
      <div className="form-actions">
        <button type="button" className="button secondary" onClick={close} disabled={busy}>Cancel</button>
        <button className="button primary" disabled={busy}>{busy ? 'Saving…' : submitLabel}</button>
      </div>
    </form>
  </Modal>
}

export function Status({ value }) {
  const label = typeof value === 'boolean' ? (value ? 'Active' : 'Inactive') : value
  return <span className={`pill ${String(label).toLowerCase()}`}>{label}</span>
}

export function DataTable({ rows, columns, id, actions, label = 'records' }) {
  const [query, setQuery] = useState('')
  const [page, setPage] = useState(0)
  const needle = query.trim().toLowerCase()
  const filtered = rows.filter(row => !needle || columns.some(([key]) => String(row[key] ?? '').toLowerCase().includes(needle)))
  const size = 12
  const index = Math.min(page, Math.max(0, Math.ceil(filtered.length / size) - 1))
  return <section className="panel table-panel">
    <div className="table-toolbar">
      <label className="search"><Search size={17} /><input aria-label={`Search ${label}`} placeholder={`Search ${label}…`}
        value={query} onChange={event => { setQuery(event.target.value); setPage(0) }} /></label>
      <span className="muted">{filtered.length} {label}</span>
    </div>
    {filtered.length ? <>
      <div className="table-scroll" tabIndex={0} aria-label={label}><table>
        <thead><tr>{columns.map(([key, name]) => <th scope="col" key={key}>{name}</th>)}{actions && <th scope="col">Actions</th>}</tr></thead>
        <tbody>{filtered.slice(index * size, (index + 1) * size).map(row => <tr key={row[id]}>
          {columns.map(([key, , render]) => <td key={key}>{render ? render(row)
            : ['is_active', 'display_status'].includes(key) ? <Status value={row[key]} />
              : typeof row[key] === 'boolean' ? (row[key] ? 'Yes' : 'No') : row[key] ?? '—'}</td>)}
          {actions && <td><div className="row-actions">{actions(row)}</div></td>}
        </tr>)}</tbody>
      </table></div>
      {filtered.length > size && <div className="pager">
        <span>{index * size + 1}–{Math.min((index + 1) * size, filtered.length)} of {filtered.length}</span>
        <button className="icon-button" aria-label="Previous page" disabled={index === 0} onClick={() => setPage(index - 1)}><ChevronLeft size={18} /></button>
        <button className="icon-button" aria-label="Next page" disabled={(index + 1) * size >= filtered.length} onClick={() => setPage(index + 1)}><ChevronRight size={18} /></button>
      </div>}
    </> : <div className="state">{needle ? 'No matching records.' : 'No records yet.'}</div>}
  </section>
}

export function PageHeader({ title, description, actions }) {
  return <header className="page-header"><div><h1>{title}</h1><p>{description}</p></div>
    {actions && <div className="page-actions">{actions}</div>}</header>
}
