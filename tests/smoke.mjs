import assert from 'node:assert/strict'

if (!process.argv.includes('--demo-database')) {
  console.error('Run against a freshly seeded disposable database: node tests/smoke.mjs --demo-database')
  process.exit(2)
}

const base = process.env.LIBRARYHUB_API ?? 'http://127.0.0.1:5121/api'
const seedPassword = 'Library@123'
const testPassword = 'Smoke!Changed123'
const tempPassword = 'Smoke!Temporary123'
const label = Date.now().toString(36)
let checks = 0

async function request(path, status, { method = 'GET', token, body } = {}) {
  const response = await fetch(base + path, {
    method, headers: {
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...(body === undefined ? {} : { 'Content-Type': 'application/json' }),
    }, body: body === undefined ? undefined : JSON.stringify(body),
  })
  const text = await response.text()
  assert.equal(response.status, status, `${method} ${path} received ${response.status} ${text}`)
  checks++
  return text ? JSON.parse(text) : undefined
}

function post(path, expected, token, body) {
  return request(path, expected, { method: 'POST', token, body })
}

function put(path, expected, token, body) {
  return request(path, expected, { method: 'PUT', token, body })
}

async function login(username, password = seedPassword) {
  return post('/auth/login', 200, null, { username, password })
}

async function changePassword(token, currentPassword, newPassword = testPassword) {
  await post('/auth/change-password', 200, token, { currentPassword, newPassword, confirmPassword: newPassword })
}

async function firstLogin(username, password = seedPassword) {
  const pending = await login(username, password)
  assert.equal(pending.user.mustChangePassword, true)
  assert.equal((await request('/auth/me', 200, { token: pending.accessToken })).mustChangePassword, true)
  await request('/permissions/me', 403, { token: pending.accessToken })
  await request('/dashboard', 403, { token: pending.accessToken })
  await changePassword(pending.accessToken, password)
  await request('/auth/me', 401, { token: pending.accessToken })
  const active = await login(username, testPassword)
  assert.equal(active.user.mustChangePassword, false)
  return active
}

await request('/dashboard', 401)
await request('/dashboard', 401, { token: 'invalid' })
await post('/auth/login', 401, null, { username: 'admin', password: 'wrong-password' })
const admin = (await firstLogin('admin')).accessToken
const viewer = (await firstLogin('viewer01')).accessToken
const assistant = (await firstLogin('assistant01')).accessToken
const librarian = (await firstLogin('librarian01')).accessToken

const adminAccess = await request('/permissions/me', 200, { token: admin })
const viewerAccess = await request('/permissions/me', 200, { token: viewer })
assert.equal(adminAccess.permissions.find(p => p.menuCode === 'BOOK_MASTER').canViewAudit, true)
assert.equal(viewerAccess.permissions.find(p => p.menuCode === 'BOOK_MASTER').canModify, false)
assert.equal(viewerAccess.permissions.some(p => p.menuCode === 'USER_MANAGEMENT'), false)
assert.ok((await request('/dashboard', 200, { token: viewer })).book_titles > 0)
await request('/users', 403, { token: viewer })
await request('/activity-logs', 403, { token: viewer })

const category = { categoryName: `Test category ${label}`, description: 'Smoke category', isActive: true }
await post('/categories', 403, viewer, category)
const categoryId = (await post('/categories', 201, assistant, category)).id
await put(`/categories/${categoryId}`, 403, assistant, category)
await post('/categories', 409, librarian, category)
await put(`/categories/${categoryId}`, 204, librarian, { ...category, description: 'Updated' })
assert.equal((await request('/categories', 200, { token: viewer })).find(row => row.category_id === categoryId).description, 'Updated')
await request('/activity-logs/menus/CATEGORY_MASTER', 403, { token: librarian })
let audit = await request(`/activity-logs/menus/CATEGORY_MASTER?recordId=${categoryId}`, 200, { token: admin })
assert.deepEqual(audit.map(event => event.action_type), ['MODIFY', 'NEW'])
assert.equal(audit[0].old_values.description, 'Smoke category')
assert.equal(audit[0].new_values.description, 'Updated')
assert.equal((await request(`/activity-logs/menus/CATEGORY_MASTER?recordId=${categoryId}&before=${audit[0].audit_id}`, 200, { token: admin })).length, 1)

const author = { authorName: `Test author ${label}`, biography: 'Test biography', nationality: 'Test', isActive: true }
const authorId = (await post('/authors', 201, admin, author)).id
await put(`/authors/${authorId}`, 204, admin, { ...author, nationality: null })
assert.ok((await request('/authors', 200, { token: viewer })).some(row => row.author_id === authorId))

const date = new Date(Date.now() + 86_400_000 * 7).toISOString().slice(0, 10)
const member = { memberCode: `M-${label}`, fullName: 'Smoke Member', email: null, phone: '5551234567',
  address: null, joinedDate: date, isActive: true }
const memberId = (await post('/members', 201, admin, member)).id
await put(`/members/${memberId}`, 204, admin, { ...member, email: 'member@example.test' })
assert.equal((await request('/members', 200, { token: viewer })).find(row => row.member_id === memberId).joined_date, date)

const book = { bookTitle: `Test book ${label}`, isbn: label, categoryId, authorId, totalQuantity: 1,
  publicationYear: 2020, publisher: null, shelfLocation: null, description: null, isActive: true }
const bookId = (await post('/books', 201, admin, book)).id
const options = await request('/books/options', 200, { token: admin })
assert.ok(options.categories.some(option => option.id === categoryId))
assert.ok(options.authors.some(option => option.id === authorId))
const issueOptions = await request('/book-issues/options', 200, { token: admin })
assert.ok(issueOptions.books.some(option => option.id === bookId))
assert.ok(issueOptions.members.some(option => option.id === memberId))
const issue = { bookId, memberId, dueDate: date, issueRemarks: 'Circulation test' }
await post('/book-issues', 403, viewer, issue)
await post('/book-issues', 400, admin, { ...issue, dueDate: '2000-01-01' })
const concurrent = await Promise.all([1, 2].map(() => fetch(base + '/book-issues', {
  method: 'POST', headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${admin}` },
  body: JSON.stringify(issue),
})))
assert.deepEqual(concurrent.map(response => response.status).sort(), [201, 400])
const issueId = (await concurrent.find(response => response.status === 201).json()).id
await put(`/books/${bookId}`, 400, admin, { ...book, totalQuantity: 0 })
await put(`/book-issues/${issueId}`, 204, admin, { dueDate: date, issueRemarks: 'Edited loan' })
assert.ok((await request('/book-issues', 200, { token: viewer })).some(row => row.issue_id === issueId))
assert.equal((await request('/books', 200, { token: viewer })).find(row => row.book_id === bookId).available_quantity, 0)
await post(`/book-returns/${issueId}`, 403, viewer, {})
await post(`/book-returns/${issueId}`, 204, librarian, { returnRemarks: 'Checked in' })
await post(`/book-returns/${issueId}`, 400, librarian, {})
await put(`/book-issues/${issueId}`, 400, admin, { dueDate: date })
assert.equal((await request('/book-returns', 200, { token: viewer })).find(row => row.issue_id === issueId).status, 'RETURNED')
assert.equal((await request('/books', 200, { token: viewer })).find(row => row.book_id === bookId).available_quantity, 1)
await put(`/books/${bookId}`, 204, admin, { ...book, totalQuantity: 2 })

const roles = await request('/roles', 200, { token: admin })
const viewerRole = roles.find(role => role.role_name === 'Viewer').role_id
const adminRole = roles.find(role => role.role_name === 'Admin').role_id
const role = { roleName: `Test role ${label}`, description: null, isActive: true }
const roleId = (await post('/roles', 201, admin, role)).id
await put(`/roles/${roleId}`, 204, admin, { ...role, description: 'Test role for union' })
await put(`/roles/${adminRole}`, 400, admin, { roleName: 'Admin', isActive: false })

const matrix = await request(`/permissions/roles/${roleId}`, 200, { token: admin })
const master = matrix.find(menu => menu.menu_code === 'MASTER').menu_id
const categories = matrix.find(menu => menu.menu_code === 'CATEGORY_MASTER').menu_id
const administration = matrix.find(menu => menu.menu_code === 'ADMINISTRATION').menu_id
const activity = matrix.find(menu => menu.menu_code === 'ACTIVITY_LOGS').menu_id
const grant = (menuId, request, status, method = 'POST') => putOrPost(method, `/permissions/roles/${roleId}/menus/${menuId}`, status, request)
const putOrPost = (method, path, status, body) => request(path, status, { method, token: admin, body })
await grant(categories, { canView: false, canModify: true }, 400)
await grant(categories, { canView: true, canModify: true }, 201)
await grant(categories, { canView: true }, 400)
await grant(master, { canView: true }, 201)
assert.ok((await request('/permissions/roles', 200, { token: admin })).some(row => row.id === roleId))

const menu = { menuName: 'Training menu', menuCode: `TEST_${label.toUpperCase()}`,
  parentMenuId: master, routePath: null, iconName: null, isActive: true, displayOrder: 50 }
const menuId = (await post('/menus', 201, admin, menu)).id
await put(`/menus/${menuId}`, 400, admin, { ...menu, parentMenuId: menuId })
await put(`/menus/${menuId}`, 400, admin, { ...menu, menuCode: 'REPLACEMENT_CODE' })
await put(`/menus/${menuId}`, 204, admin, { ...menu, menuName: 'Training workspace', routePath: `/training-${label}` })
assert.ok((await request('/menus/options', 200, { token: admin })).some(row => row.id === menuId))
assert.ok((await request('/menus', 200, { token: admin })).some(row => row.menu_id === menuId))
await grant(menuId, { canView: true }, 201)

const user = { username: `employee-${label}`, fullName: 'Smoke Employee', email: `employee-${label}@example.test`,
  password: tempPassword, isActive: true }
const userId = (await post('/users', 201, admin, user)).id
await post('/auth/login', 401, null, { username: user.username, password: tempPassword })
await put(`/users/${userId}`, 204, admin, { ...user, fullName: 'Updated Employee' })
assert.ok((await request('/users/roles', 200, { token: admin })).some(row => row.id === roleId))
await put(`/users/${userId}/roles`, 204, admin, { roleIds: [roleId] })
const employee = await firstLogin(user.username, tempPassword)
const employeeToken = employee.accessToken
await request('/books', 403, { token: employeeToken })
const employeeAccess = await request('/permissions/me', 200, { token: employeeToken })
assert.equal(employeeAccess.menus.find(node => node.menuCode === 'MASTER').children.find(node => node.menuId === menuId).routePath, `/training-${label}`)
await put(`/users/${userId}/roles`, 204, admin, { roleIds: [roleId, viewerRole] })
const combined = await request('/permissions/me', 200, { token: employeeToken })
assert.equal(combined.roles.length, 2)
assert.equal(combined.permissions.find(p => p.menuId === categories).canModify, true)
assert.equal(combined.permissions.find(p => p.menuCode === 'BOOK_MASTER').canView, true)
await put(`/categories/${categoryId}`, 204, employeeToken, category)
await grant(categories, { canView: true }, 204, 'PUT')
await put(`/categories/${categoryId}`, 403, employeeToken, category)
await grant(master, { canView: false }, 204, 'PUT')
await request(`/activity-logs/menus/${menu.menuCode}`, 403, { token: employeeToken })
assert.equal((await request('/permissions/me', 200, { token: employeeToken })).permissions.some(p => p.menuId === menuId), true)
await put(`/users/${userId}/roles`, 204, admin, { roleIds: [roleId] })
assert.equal((await request('/permissions/me', 200, { token: employeeToken })).permissions.length, 0)
await request('/categories', 403, { token: employeeToken })
await grant(master, { canView: true }, 204, 'PUT')
await put(`/menus/${menuId}`, 204, admin, { ...menu, isActive: false })
assert.equal((await request('/permissions/me', 200, { token: employeeToken })).permissions.some(p => p.menuId === menuId), false)
await put(`/menus/${menuId}`, 204, admin, { ...menu, isActive: true })
await grant(administration, { canView: true }, 201)
await grant(activity, { canView: true }, 201)
assert.deepEqual(await request('/activity-logs', 200, { token: employeeToken }), [])
await grant(categories, { canView: true, canViewAudit: true }, 204, 'PUT')
const filteredAudit = await request('/activity-logs', 200, { token: employeeToken })
assert.ok(filteredAudit.length > 0 && filteredAudit.every(event => event.menu_code === 'CATEGORY_MASTER'))
await request('/activity-logs/menus/BOOK_MASTER', 403, { token: employeeToken })
await put(`/users/${userId}`, 204, admin, { ...user, fullName: 'Updated Employee', isActive: false })
await request('/auth/me', 401, { token: employeeToken })
await put(`/users/${userId}`, 204, admin, { ...user, fullName: 'Updated Employee', isActive: true })
await put(`/roles/${roleId}`, 204, admin, { ...role, isActive: false })
await request('/auth/me', 401, { token: employeeToken })
await put(`/roles/${roleId}`, 204, admin, role)
await put(`/users/${userId}/password`, 204, admin, { password: tempPassword })
await request('/auth/me', 401, { token: employeeToken })
const reset = await login(user.username, tempPassword)
assert.equal(reset.user.mustChangePassword, true)
await request('/categories', 403, { token: reset.accessToken })

const listed = (await request('/users', 200, { token: admin })).find(row => row.user_id === userId)
assert.equal(listed.full_name, 'Updated Employee')
assert.ok(!('password_hash' in listed))
audit = await request(`/activity-logs/menus/USER_MANAGEMENT?recordId=${userId}`, 200, { token: admin })
for (const action of ['NEW', 'MODIFY', 'ASSIGN_ROLE', 'CHANGE_PASSWORD', 'RESET_PASSWORD'])
  assert.ok(audit.some(event => event.action_type === action), `Missing ${action}`)
assert.ok(!JSON.stringify(audit).includes('password_hash'))
assert.ok(!JSON.stringify(audit).includes(tempPassword))
assert.ok((await request('/activity-logs', 200, { token: admin })).some(event => event.action_type === 'RETURN'))
console.log(`Passed ${checks} HTTP status checks, two concurrent checkouts, and data and audit assertions.`)
