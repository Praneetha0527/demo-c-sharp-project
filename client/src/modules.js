const field = (key, label, type = 'text', extra = {}) => ({ key, label, type, ...extra })
const active = field('is_active', 'Active', 'checkbox', { initial: true })
const required = (length) => ({ required: true, maxLength: length })
const optional = (length) => ({ maxLength: length })
const today = () => {
  const date = new Date()
  date.setMinutes(date.getMinutes() - date.getTimezoneOffset())
  return date.toISOString().slice(0, 10)
}

export const password = field('password', 'Temporary password', 'password',
  { required: true, minLength: 8, maxLength: 72 })
export const remarks = field('issue_remarks', 'Issue remarks', 'textarea', optional(500))
export const dueDate = field('due_date', 'Due date', 'date', { required: true })
export const issueFields = [
  field('book_id', 'Book', 'select', { required: true, options: 'books' }),
  field('member_id', 'Member', 'select', { required: true, options: 'members' }),
  dueDate, remarks,
]
export const returnFields = [field('return_remarks', 'Return remarks', 'textarea', optional(500))]
export const issueColumns = [
  ['issue_code', 'Reference'], ['book_title', 'Book'], ['member_name', 'Member'],
  ['issue_date', 'Issued'], ['due_date', 'Due'], ['display_status', 'Status'],
]
export const modules = {
  BOOK_MASTER: {
    title: 'Book Master', path: '/books', key: 'book_id', singular: 'book',
    description: 'Manage your catalog and track available copies.',
    columns: [['book_title', 'Title'], ['isbn', 'ISBN'], ['category_name', 'Category'],
      ['author_name', 'Author'], ['available_quantity', 'Available'], ['total_quantity', 'Total'], ['is_active', 'Status']],
    options: '/books/options',
    fields: [
      field('book_title', 'Title', 'text', required(250)), field('isbn', 'ISBN', 'text', required(20)),
      field('category_id', 'Category', 'select', { required: true, options: 'categories' }),
      field('author_id', 'Author', 'select', { required: true, options: 'authors' }),
      field('publisher', 'Publisher', 'text', optional(150)),
      field('publication_year', 'Publication year', 'number', { min: 1 }),
      field('total_quantity', 'Total copies', 'number', { min: 0, required: true, initial: 1 }),
      field('shelf_location', 'Shelf location', 'text', optional(50)),
      field('description', 'Description', 'textarea', optional(1000)), active,
    ],
  },
  CATEGORY_MASTER: {
    title: 'Category Master', path: '/categories', key: 'category_id', singular: 'category',
    description: 'Organize the collection by subject and genre.',
    columns: [['category_name', 'Category'], ['description', 'Description'], ['is_active', 'Status']],
    fields: [field('category_name', 'Category name', 'text', required(100)),
      field('description', 'Description', 'textarea', optional(500)), active],
  },
  AUTHOR_MASTER: {
    title: 'Author Master', path: '/authors', key: 'author_id', singular: 'author',
    description: 'Maintain the authors associated with the catalog.',
    columns: [['author_name', 'Author'], ['nationality', 'Nationality'], ['is_active', 'Status']],
    fields: [field('author_name', 'Author name', 'text', required(150)),
      field('nationality', 'Nationality', 'text', optional(100)),
      field('biography', 'Biography', 'textarea', optional(1000)), active],
  },
  MEMBER_MASTER: {
    title: 'Member Master', path: '/members', key: 'member_id', singular: 'member',
    description: 'Maintain borrowing accounts and member contact details.',
    columns: [['member_code', 'Code'], ['full_name', 'Member'], ['email', 'Email'], ['phone', 'Phone'],
      ['joined_date', 'Joined'], ['is_active', 'Status']],
    fields: [field('member_code', 'Member code', 'text', required(20)),
      field('full_name', 'Full name', 'text', required(150)), field('email', 'Email', 'email', optional(150)),
      field('phone', 'Phone', 'tel', required(20)), field('address', 'Address', 'textarea', optional(500)),
      field('joined_date', 'Joined date', 'date', { required: true, initial: today }), active],
  },
  ROLE_MANAGEMENT: {
    title: 'Role Management', path: '/roles', key: 'role_id', singular: 'role',
    description: 'Create roles that can be assigned to staff accounts.',
    columns: [['role_name', 'Role'], ['description', 'Description'], ['is_active', 'Status']],
    fields: [field('role_name', 'Role name', 'text', required(50)),
      field('description', 'Description', 'textarea', optional(250)), active],
  },
  MENU_MANAGEMENT: {
    title: 'Menu Management', path: '/menus', key: 'menu_id', singular: 'menu',
    description: 'Configure navigation labels, hierarchy, routes and visibility.',
    columns: [['display_order', 'Order'], ['menu_name', 'Menu'], ['menu_code', 'Code'], ['route_path', 'Route'],
      ['parent_name', 'Parent'], ['is_active', 'Status']],
    options: '/menus/options',
    fields: [field('menu_code', 'Menu code', 'text', { ...required(50), immutable: true, pattern: '[A-Z][A-Z0-9_]*' }),
      field('menu_name', 'Menu name', 'text', required(100)),
      field('parent_menu_id', 'Parent menu', 'select', { options: 'parents' }),
      field('route_path', 'Route path', 'text', { ...optional(200), placeholder: '/reports' }),
      field('icon_name', 'Icon name', 'text', optional(50)),
      field('display_order', 'Display order', 'number', { min: 0, required: true, initial: 0 }), active],
  },
  USER_MANAGEMENT: {
    title: 'User Management', path: '/users', key: 'user_id', singular: 'user',
    description: 'Manage staff accounts, role assignments and password resets.',
    columns: [['full_name', 'Name'], ['username', 'Username'], ['email', 'Email'], ['role_names', 'Roles'],
      ['is_active', 'Status'], ['must_change_password', 'Password change required']],
    options: '/users/roles',
    fields: [field('username', 'Username', 'text', required(50)),
      field('full_name', 'Full name', 'text', required(100)), field('email', 'Email', 'email', required(150)), active],
  },
}
