import { useCallback, useEffect, useRef, useState } from 'react'
import { BrowserRouter, Link, Navigate, NavLink, useLocation } from 'react-router-dom'
import {
  ArrowLeftRight, BookDown, BookOpen, BookUp, Contact, Database, History, KeyRound,
  Layers, LayoutDashboard, LibraryBig, LogOut, Menu, PenTool, RefreshCw, Shield,
  ShieldCheck, Users, X,
} from 'lucide-react'
import { api, messageOf, sessionKey } from './api'
import { modules } from './modules'
import { Activity, Circulation, Dashboard, MasterScreen, Permissions } from './screens'
import { Loading, Notice, PageHeader } from './ui'
import './App.css'

const icons = {
  ArrowLeftRight, BookDown, BookOpen, BookUp, Contact, Database, History, KeyRound,
  Layers, LayoutDashboard, Menu, PenTool, Shield, ShieldCheck, Users,
}

function Brand() {
  return <div className="brand"><span className="brand-mark"><LibraryBig size={24} /></span><strong>LibraryHub</strong></div>
}

function AuthScreen({ user, onLogin, onLogout, onCancel, feedback }) {
  const change = Boolean(user)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function submit(event) {
    event.preventDefault()
    const body = Object.fromEntries(new FormData(event.currentTarget))
    setBusy(true)
    setError('')
    try {
      if (change) {
        await api('/auth/change-password', { method: 'POST', body })
        onLogout('Password changed. Sign in with your new password.')
      } else {
        const login = await api('/auth/login', { method: 'POST', body, token: null })
        await onLogin(login)
      }
    } catch (failure) { setError(messageOf(failure)) }
    finally { setBusy(false) }
  }

  return <main className="auth">
    <section className="auth-cover">
      <Brand />
      <div><LibraryBig size={78} strokeWidth={0.8} aria-hidden="true" />
        <p className="cover-title">Library management</p>
        <p>Catalog books, manage memberships and keep track of loans.</p>
      </div>
    </section>
    <section className="auth-main">
      <div className="auth-box">
        <h1>{change ? 'Change your password' : 'Sign in'}</h1>
        <p>{change ? (onCancel ? `Set a new password for ${user.username}.` : `Set a new password for ${user.username} before entering your workspace.`)
          : 'Enter your staff credentials to open your workspace.'}</p>
        <Notice kind="success">{feedback}</Notice>
        <Notice>{error}</Notice>
        <form onSubmit={submit}>
          <fieldset className="auth-fields" disabled={busy}>
            {change ? <>
              <label>Current password<input type="password" name="currentPassword" required maxLength={72} autoComplete="current-password" /></label>
              <label>New password<input type="password" name="newPassword" required minLength={8} maxLength={72} autoComplete="new-password" /></label>
              <label>Confirm new password<input type="password" name="confirmPassword" required minLength={8} maxLength={72} autoComplete="new-password" /></label>
            </> : <>
              <label>Username<input name="username" required maxLength={50} autoComplete="username" /></label>
              <label>Password<input type="password" name="password" required maxLength={72} autoComplete="current-password" /></label>
            </>}
          </fieldset>
          <button className="button primary auth-submit" disabled={busy}>{busy ? 'Please wait…' : change ? 'Change password' : 'Sign in'}</button>
        </form>
        {change && <button className="text-button auth-signout" disabled={busy}
          onClick={onCancel ?? (() => onLogout())}>{onCancel ? "Back to workspace" : "Sign out"}</button>}
      </div>
    </section>
  </main>
}

const flatten = nodes => nodes.flatMap(node => [node, ...flatten(node.children)])

function MenuTree({ nodes, onNavigate, depth = 0 }) {
  return <ul className={depth ? 'nested' : 'menu-list'}>
    {nodes.map(node => {
      const Icon = icons[node.iconName] ?? BookOpen
      return <li key={node.menuId}>
        {node.routePath
          ? <NavLink to={node.routePath} end onClick={onNavigate}><Icon size={17} />{node.menuName}</NavLink>
          : <span className="nav-group">{node.menuName}</span>}
        {node.children.length > 0 && <MenuTree nodes={node.children} onNavigate={onNavigate} depth={depth + 1} />}
      </li>
    })}
  </ul>
}

function Workspace({ session, logout, reload, changePassword, error }) {
  const [sidebar, setSidebar] = useState(false)
  const location = useLocation()
  const routes = flatten(session.access.menus).filter(menu => menu.routePath && menu.canView)
  const current = routes.find(menu => menu.routePath === location.pathname.replace(/\/$/, ''))
  const first = routes.find(menu => menu.menuCode === 'DASHBOARD') ?? routes[0]
  if (location.pathname === '/' && first) return <Navigate to={first.routePath} replace />

  let screen
  if (!current) {
    screen = <PageHeader title={location.pathname === '/' ? 'No modules assigned' : 'Page unavailable'}
      description={location.pathname === '/' ? 'Ask an administrator to grant access to your role.'
        : 'This page may have moved or your role may not have access.'}
      actions={first && <Link className="button secondary" to={first.routePath}>Open {first.menuName}</Link>} />
  } else {
    const props = { key: current.menuCode, menu: current, refreshAccess: reload }
    if (current.menuCode === 'DASHBOARD') screen = <Dashboard {...props} name={session.user.fullName.split(' ')[0]} menus={routes} />
    else if (modules[current.menuCode]) screen = <MasterScreen {...props} />
    else if (['BOOK_ISSUE', 'BOOK_RETURN'].includes(current.menuCode)) screen = <Circulation {...props} />
    else if (current.menuCode === 'PERMISSION_MANAGEMENT') screen = <Permissions {...props} />
    else if (current.menuCode === 'ACTIVITY_LOGS') screen = <Activity {...props} />
    else screen = <PageHeader title={current.menuName} description="This menu is configured and is awaiting a corresponding application screen." />
  }

  return <div className="workspace">
    <a className="skip-link" href="#main">Skip to content</a>
    {sidebar && <button className="scrim" aria-label="Close menu" onClick={() => setSidebar(false)} />}
    <aside id="sidebar" className={sidebar ? 'sidebar open' : 'sidebar'}>
      <div className="sidebar-top"><Brand /><button className="icon-button close-sidebar" aria-label="Close navigation"
        onClick={() => setSidebar(false)}><X size={20} /></button></div>
      <nav aria-label="Workspace"><MenuTree nodes={session.access.menus} onNavigate={() => setSidebar(false)} /></nav>
      <div className="sidebar-bottom">
        <button onClick={changePassword}><KeyRound size={17} /> Change password</button>
        <button onClick={() => logout()}><LogOut size={17} /> Sign out</button>
      </div>
    </aside>
    <div className="main-layout">
      <header className="topbar">
        <div className="topbar-context">
          <button className="icon-button open-sidebar" aria-label="Open navigation" aria-controls="sidebar" aria-expanded={sidebar}
            onClick={() => setSidebar(true)}><Menu size={22} /></button>
          <span>Workspace</span>
        </div>
        <div className="topbar-user">
          <button className="icon-button" aria-label="Refresh permissions" title="Refresh permissions" onClick={reload}><RefreshCw size={17} /></button>
          <span className="avatar" aria-hidden="true">{session.user.fullName.split(/\s+/).slice(0, 2).map(name => name[0]).join('').toUpperCase()}</span>
          <div className="user-text"><strong>{session.user.fullName}</strong><small>{session.access.roles.join(' · ')}</small></div>
        </div>
      </header>
      <main id="main" className="content"><Notice>{error}</Notice>{screen}</main>
    </div>
  </div>
}

function AppSession() {
  const [session, setSession] = useState(null)
  const [checking, setChecking] = useState(() => Boolean(sessionStorage.getItem(sessionKey)))
  const [feedback, setFeedback] = useState('')
  const [error, setError] = useState('')
  const [changing, setChanging] = useState(false)
  const requestNumber = useRef(0)
  const logout = useCallback((message = '') => {
    requestNumber.current++
    sessionStorage.removeItem(sessionKey)
    setChanging(false)
    setSession(null)
    setChecking(false)
    setError('')
    setFeedback(message)
  }, [])

  const load = useCallback(async (token, knownUser) => {
    const number = ++requestNumber.current
    const current = () => requestNumber.current === number && sessionStorage.getItem(sessionKey) === token
    try {
      const user = knownUser ?? await api('/auth/me', { token })
      const access = user.mustChangePassword ? null : await api('/permissions/me', { token })
      if (current()) {
        setSession({ user, access })
        setError('')
      }
    } catch (failure) {
      if (current()) setError(messageOf(failure))
    } finally { if (current()) setChecking(false) }
  }, [])

  useEffect(() => {
    const expire = () => logout('Your session ended. Sign in again to continue.')
    window.addEventListener('libraryhub:expired', expire)
    const token = sessionStorage.getItem(sessionKey)
    if (token) Promise.resolve().then(() => load(token))
    return () => window.removeEventListener('libraryhub:expired', expire)
  }, [load, logout])

  function reload() {
    const token = sessionStorage.getItem(sessionKey)
    if (token) Promise.resolve().then(() => load(token))
  }

  async function login(result) {
    sessionStorage.setItem(sessionKey, result.accessToken)
    setFeedback('')
    await load(result.accessToken, result.user)
  }

  if (checking) return <Loading />
  if (!session && error && sessionStorage.getItem(sessionKey)) return <main className="recovery panel">
    <Brand /><Notice>{error}</Notice><button className="button primary" onClick={reload}>Try again</button>{' '}
    <button className="button secondary" onClick={() => logout()}>Sign out</button>
  </main>
  if (!session || session.user.mustChangePassword || changing) return <AuthScreen key={session ? 'change' : 'login'}
    user={session?.user} onLogin={login} onLogout={logout} feedback={feedback}
    onCancel={changing && !session?.user.mustChangePassword ? () => setChanging(false) : undefined} />
  return <Workspace session={session} logout={logout} reload={reload} changePassword={() => setChanging(true)} error={error} />
}

export default function App() {
  return <BrowserRouter><AppSession /></BrowserRouter>
}
