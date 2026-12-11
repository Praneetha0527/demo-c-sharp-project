import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { BookCopy, BookOpen, CalendarClock, CheckCircle2, CircleUserRound, Clock3, Plus, Users } from 'lucide-react'
import { api, messageOf } from './api'
import { dueDate, issueColumns, issueFields, modules, password, remarks, returnFields } from './modules'
import { DataTable, Loading, Modal, Notice, PageHeader, RecordForm } from './ui'

function useData(path, optionsPath, revision = 0) {
  const [result, setResult] = useState(null)
  useEffect(() => {
    if (!path) return
    const controller = new AbortController()
    const { signal } = controller
    Promise.all([api(path, { signal }), optionsPath ? api(optionsPath, { signal }) : null])
      .then(([data, options]) => setResult({ path, revision, data, options }))
      .catch(error => {
        if (!signal.aborted) setResult({ path, revision, error: messageOf(error) })
      })
    return () => controller.abort()
  }, [path, optionsPath, revision])
  return result?.path === path && result?.revision === revision ? result : null
}

export function Dashboard({ name, menu, menus }) {
  const result = useData('/dashboard')
  const metrics = [
    ['book_titles', 'Catalog titles', BookOpen, 'blue'],
    ['available_copies', 'Available copies', BookCopy, 'green'],
    ['active_members', 'Active members', Users, 'purple'],
    ['out_on_loan', 'On loan', Clock3, 'blue'],
    ['overdue', 'Overdue loans', CalendarClock, 'orange'],
    ['returned', 'Returned loans', CheckCircle2, 'green'],
  ]
  const shortcuts = menus.filter(item => ['BOOK_MASTER', 'BOOK_ISSUE', 'BOOK_RETURN'].includes(item.menuCode) && item.routePath)
  return <>
    <PageHeader title={menu.menuName} description="A snapshot of your collection, members and circulation." />
    <section className="dashboard-banner">
      <div><h2>Welcome, {name}.</h2><p>Use your workspace to manage the catalog and day-to-day circulation.</p></div>
      <BookOpen size={150} strokeWidth={0.6} aria-hidden="true" />
    </section>
    {!result ? <Loading /> : result.error ? <Notice>{result.error}</Notice> : <div className="metrics">
      {metrics.map(([key, label, Icon, color]) => <article className="panel metric" key={key}>
        <span className={`metric-icon ${color}`}><Icon size={20} /></span>
        <div><p>{label}</p><strong>{result.data[key].toLocaleString()}</strong></div>
      </article>)}
    </div>}
    {shortcuts.length > 0 && <section className="quick-links panel"><h2>Quick access</h2>
      {shortcuts.map(item => <Link className="button secondary" key={item.menuId} to={item.routePath}>{item.menuName}</Link>)}
    </section>}
  </>
}

function RoleForm({ row, roles, close, save }) {
  const [selected, setSelected] = useState(row.role_ids)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  async function submit(event) {
    event.preventDefault()
    setBusy(true)
    setError('')
    try { await save({ roleIds: selected }) }
    catch (failure) { setError(messageOf(failure)); setBusy(false) }
  }
  return <Modal title={`Assign roles to ${row.username}`} close={close} busy={busy}>
    <form onSubmit={submit}>
      <p className="muted">A user needs at least one active role to sign in.</p>
      <fieldset disabled={busy} className="role-list">
        {roles.map(role => <label key={role.id} className="check">
          <input type="checkbox" checked={selected.includes(role.id)}
            onChange={event => setSelected(event.target.checked ? [...selected, role.id] : selected.filter(id => id !== role.id))} />
          {role.label}{!role.active && ' (inactive)'}
        </label>)}
      </fieldset>
      <Notice>{error}</Notice>
      <div className="form-actions"><button className="button primary" disabled={busy}>{busy ? 'Saving…' : 'Save roles'}</button></div>
    </form>
  </Modal>
}

function RecordDetails({ row, fields, options, close, title }) {
  return <Modal title={title} close={close}><dl className="detail-grid">
    {fields.map(field => {
      const raw = row[field.key]
      const value = field.type === 'checkbox' ? (raw ? 'Yes' : 'No')
        : options?.[field.options]?.find(choice => choice.id === raw)?.label ?? raw
      return <div key={field.key}><dt>{field.label}</dt><dd>{value || value === 0 ? value : '—'}</dd></div>
    })}
  </dl></Modal>
}

function AuditLink({ onClick }) {
  return <button className="button secondary" onClick={onClick}>View audit</button>
}

function useAuditDialog(menu) {
  const [show, setShow] = useState(false)
  return {
    button: menu.canViewAudit ? <AuditLink onClick={() => setShow(true)} /> : null,
    dialog: show ? <Modal title={`${menu.menuName} audit`} close={() => setShow(false)}>
      <AuditList path={`/activity-logs/menus/${menu.menuCode}`} />
    </Modal> : null,
  }
}

export function MasterScreen({ menu, refreshAccess }) {
  const config = modules[menu.menuCode]
  const [revision, setRevision] = useState(0)
  const [dialog, setDialog] = useState(null)
  const [notice, setNotice] = useState('')
  const result = useData(config.path, config.options, revision)
  const audit = useAuditDialog(menu)
  const isUser = menu.menuCode === 'USER_MANAGEMENT'
  const isMenu = menu.menuCode === 'MENU_MANAGEMENT'
  const options = isMenu
    ? { parents: result?.options?.filter(item => item.id !== dialog?.row?.menu_id) ?? [] }
    : result?.options ?? {}
  const records = (result?.data ?? []).map(row => ({
    ...row,
    ...(isUser ? { role_names: row.role_ids.map(id => options.find(role => role.id === id)?.label ?? id).join(', ') } : null),
    ...(isMenu ? { parent_name: options.parents.find(parent => parent.id === row.parent_menu_id)?.label } : null),
  }))
  const open = (type, row = null) => setDialog({ type, row })
  const close = () => setDialog(null)
  async function save(path, method, body, feedback) {
    await api(path, { method, body })
    setDialog(null)
    setNotice(feedback)
    setRevision(value => value + 1)
    if (isUser || isMenu || menu.menuCode === 'ROLE_MANAGEMENT') refreshAccess()
  }
  const rowPath = dialog?.row && `${config.path}/${dialog.row[config.key]}`
  return <>
    <PageHeader title={menu.menuName} description={config.description} actions={<>
      {audit.button}
      {menu.canNew && <button className="button primary" disabled={!result || result.error} onClick={() => open('create')}>
        <Plus size={18} /> New {config.singular}
      </button>}
    </>} />
    <Notice kind="success">{notice}</Notice>
    {!result ? <Loading /> : result.error ? <Notice>{result.error}</Notice>
      : <DataTable rows={records} id={config.key} columns={config.columns} actions={row => <>
        <button className="text-button" onClick={() => open('view', row)}>Details</button>
        {menu.canModify && <button className="text-button" onClick={() => open('edit', row)}>Edit</button>}
        {isUser && menu.canModify && <>
          <button className="text-button" onClick={() => open('roles', row)}>Roles</button>
          <button className="text-button" onClick={() => open('reset', row)}>Reset password</button>
        </>}
      </>} />}
    {dialog?.type === 'view' && <RecordDetails title={`${config.title} details`} row={dialog.row}
      fields={config.fields} options={options} close={close} />}
    {['create', 'edit'].includes(dialog?.type) && <RecordForm
      title={`${dialog.row ? 'Edit' : 'New'} ${config.singular}`} row={dialog.row} options={options} close={close}
      fields={isUser && !dialog.row ? [...config.fields, password] : config.fields}
      save={body => save(rowPath ?? config.path, rowPath ? 'PUT' : 'POST', body,
        isUser && !rowPath ? 'User created. Assign at least one active role before their first sign-in.' : 'Record saved.')} />}
    {dialog?.type === 'roles' && <RoleForm row={dialog.row} roles={options} close={close}
      save={body => save(`${rowPath}/roles`, 'PUT', body, 'Roles updated.')} />}
    {dialog?.type === 'reset' && <RecordForm title={`Reset password for ${dialog.row.username}`}
      fields={[password]} close={close} submitLabel="Reset password"
      save={body => save(`${rowPath}/password`, 'PUT', body, 'Password reset. The user must change it at their next sign-in.')} />}
    {audit.dialog}
  </>
}

export function Circulation({ menu }) {
  const returns = menu.menuCode === 'BOOK_RETURN'
  const path = returns ? '/book-returns' : '/book-issues'
  const [revision, setRevision] = useState(0)
  const [dialog, setDialog] = useState(null)
  const [notice, setNotice] = useState('')
  const result = useData(path, !returns && menu.canNew ? '/book-issues/options' : null, revision)
  const audit = useAuditDialog(menu)
  const close = () => setDialog(null)
  const columns = returns ? [...issueColumns, ['return_date', 'Returned']] : issueColumns
  const type = dialog?.type
  async function save(body) {
    const url = dialog.row ? `${path}/${dialog.row.issue_id}` : path
    await api(url, { method: type === 'edit' ? 'PUT' : 'POST', body })
    close()
    setNotice(type === 'return' ? 'Book returned.' : type === 'create' ? 'Book issued.' : 'Loan updated.')
    setRevision(value => value + 1)
  }
  return <>
    <PageHeader title={menu.menuName}
      description={returns ? 'Check in outstanding loans and review return history.' : 'Check out available copies and manage existing loans.'}
      actions={<>{audit.button}{!returns && menu.canNew && <button className="button primary"
        disabled={!result || result.error} onClick={() => setDialog({ type: 'create' })}><Plus size={18} /> Issue book</button>}</>} />
    <Notice kind="success">{notice}</Notice>
    {!result ? <Loading /> : result.error ? <Notice>{result.error}</Notice>
      : <DataTable label="loans" rows={result.data} id="issue_id" columns={columns} actions={row => <>
        <button className="text-button" onClick={() => setDialog({ type: 'view', row })}>Details</button>
        {row.status === 'ISSUED' && returns && menu.canNew &&
          <button className="text-button" onClick={() => setDialog({ type: 'return', row })}>Return</button>}
        {row.status === 'ISSUED' && !returns && menu.canModify &&
          <button className="text-button" onClick={() => setDialog({ type: 'edit', row })}>Edit</button>}
      </>} />}
    {type === 'view' && <RecordDetails close={close} title="Loan details" row={dialog.row}
      fields={[...columns.map(([key, label]) => ({ key, label })),
        ...(!returns ? [{ key: 'return_date', label: 'Returned' }] : []), remarks, ...returnFields]} />}
    {type && type !== 'view' && <RecordForm
      title={type === 'create' ? 'Issue book' : type === 'return' ? `Return ${dialog.row.book_title}` : 'Edit loan'}
      row={type === 'edit' ? dialog.row : null}
      fields={type === 'create' ? issueFields : type === 'edit' ? [dueDate, remarks] : returnFields}
      options={result?.options} close={close} save={save}
      submitLabel={type === 'return' ? 'Confirm return' : type === 'create' ? 'Issue book' : 'Save changes'} />}
    {audit.dialog}
  </>
}

const permissionFields = [
  ['can_view', 'View'], ['can_new', 'New'], ['can_modify', 'Modify'], ['can_view_audit', 'View Audit'],
]

function PermissionRow({ row, menu, roleId, onSaved, names }) {
  const [values, setValues] = useState(row)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const allowed = row.is_assigned ? menu.canModify : menu.canNew
  const changed = permissionFields.some(([key]) => Boolean(values[key]) !== Boolean(row[key]))
  function toggle(key, checked) {
    setValues(previous => key === 'can_view' && !checked
      ? { ...previous, can_view: false, can_new: false, can_modify: false, can_view_audit: false }
      : { ...previous, [key]: checked })
  }
  async function save() {
    setBusy(true)
    setError('')
    try {
      await api(`/permissions/roles/${roleId}/menus/${row.menu_id}`, {
        method: row.is_assigned ? 'PUT' : 'POST',
        body: { canView: values.can_view, canNew: values.can_new,
          canModify: values.can_modify, canViewAudit: values.can_view_audit },
      })
      onSaved({ ...values, is_assigned: true })
    } catch (failure) { setError(messageOf(failure)) }
    finally { setBusy(false) }
  }
  return <tr>
    <td><strong>{row.menu_name}</strong><small className="cell-note">
      {names.get(row.parent_menu_id) || 'Top level'}{!row.is_active && ' · Inactive'}
    </small></td>
    {permissionFields.map(([key, label]) => <td key={key}><input type="checkbox"
      aria-label={`${row.menu_name} ${label}`} checked={values[key]} onChange={event => toggle(key, event.target.checked)}
      disabled={!allowed || busy || (key !== 'can_view' && !values.can_view)} /></td>)}
    <td>{allowed && <button className="button secondary" disabled={!changed || busy} onClick={save}>{busy ? 'Saving…' : 'Save'}</button>}
      <Notice>{error}</Notice></td>
  </tr>
}

function PermissionMatrix({ roleId, menu, refreshAccess }) {
  const result = useData(`/permissions/roles/${roleId}`)
  const [overrides, setOverrides] = useState({})
  const [notice, setNotice] = useState('')
  if (!result) return <Loading />
  if (result.error) return <Notice>{result.error}</Notice>
  const names = new Map(result.data.map(row => [row.menu_id, row.menu_name]))
  return <>
    <Notice kind="success">{notice}</Notice>
    <div className="table-scroll panel" tabIndex={0} aria-label="Permission matrix">
      <table><thead><tr><th scope="col">Menu</th>
        {permissionFields.map(([key, label]) => <th key={key} scope="col">{label}</th>)}<th scope="col">Actions</th>
      </tr></thead><tbody>{result.data.map(initial => {
        const row = overrides[initial.menu_id] ?? initial
        return <PermissionRow key={row.menu_id} row={row} names={names} roleId={roleId} menu={menu}
          onSaved={updated => {
            setOverrides(previous => ({ ...previous, [row.menu_id]: updated }))
            setNotice(`Permissions saved for ${row.menu_name}.`)
            refreshAccess()
          }} />
      })}</tbody></table>
    </div>
  </>
}

export function Permissions({ menu, refreshAccess }) {
  const result = useData('/permissions/roles')
  const [selected, setSelected] = useState('')
  const audit = useAuditDialog(menu)
  return <>
    <PageHeader title={menu.menuName} description="Grant actions by role and menu. Give View access to each parent menu so its children are reachable."
      actions={audit.button} />
    {!result ? <Loading /> : result.error ? <Notice>{result.error}</Notice> : <>
      <label className="role-select">Role<select aria-label="Role" value={selected} onChange={event => setSelected(event.target.value)}>
        <option value="">Choose a role…</option>
        {result.data.map(role => <option key={role.id} value={role.id}>{role.label}{!role.active && ' (inactive)'}</option>)}
      </select></label>
      {selected && <PermissionMatrix key={selected} roleId={selected} menu={menu} refreshAccess={refreshAccess} />}
    </>}
    {audit.dialog}
  </>
}

function AuditList({ path }) {
  const [history, setHistory] = useState([null])
  const [selected, setSelected] = useState(null)
  const before = history.at(-1)
  const result = useData(before ? `${path}?before=${before}` : path)
  const columns = [
    ['created_at', 'Time', row => new Date(row.created_at).toLocaleString()],
    ['username', 'Actor', row => <span className="actor"><CircleUserRound size={16} />{row.username}</span>],
    ['menu_name', 'Module'], ['action_type', 'Action'], ['record_id', 'Record'], ['description', 'Description'],
  ]
  if (!result) return <Loading />
  if (result.error) return <Notice>{result.error}</Notice>
  return <>
    <DataTable key={before ?? 'first'} label="audit events" id="audit_id" rows={result.data} columns={columns}
      actions={row => <button className="text-button" onClick={() => setSelected(row)}>Changes</button>} />
    <div className="audit-pager">
      <button className="button secondary" disabled={history.length < 2} onClick={() => setHistory(history.slice(0, -1))}>Newer events</button>
      <button className="button secondary" disabled={result.data.length < 50}
        onClick={() => setHistory([...history, result.data.at(-1).audit_id])}>Older events</button>
    </div>
    {selected && <Modal title={selected.description} close={() => setSelected(null)}>
      <div className="audit-values">
        <section><h3>Before</h3><pre>{JSON.stringify(selected.old_values, null, 2) ?? '—'}</pre></section>
        <section><h3>After</h3><pre>{JSON.stringify(selected.new_values, null, 2) ?? '—'}</pre></section>
      </div>
    </Modal>}
  </>
}

export function Activity({ menu }) {
  return <>
    <PageHeader title={menu.menuName} description="Inspect the changes recorded for modules you have permission to audit." />
    <AuditList path="/activity-logs" />
  </>
}
