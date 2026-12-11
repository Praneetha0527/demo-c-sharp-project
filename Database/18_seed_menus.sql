BEGIN;
INSERT INTO menus
(
    menu_code,
    menu_name,
    parent_menu_id,
    route_path,
    icon_name,
    display_order,
    is_active
)
VALUES
(
    'DASHBOARD',
    'Dashboard',
    NULL,
    '/dashboard',
    'LayoutDashboard',
    1,
    TRUE
),
(
    'MASTER',
    'Master',
    NULL,
    NULL,
    'Database',
    2,
    TRUE
),
(
    'TRANSACTIONS',
    'Transactions',
    NULL,
    NULL,
    'ArrowLeftRight',
    3,
    TRUE
),
(
    'ADMINISTRATION',
    'Administration',
    NULL,
    NULL,
    'ShieldCheck',
    4,
    TRUE
);

INSERT INTO menus
(
    menu_code,
    menu_name,
    parent_menu_id,
    route_path,
    icon_name,
    display_order,
    is_active
)
SELECT
    child.menu_code,
    child.menu_name,
    parent.menu_id,
    child.route_path,
    child.icon_name,
    child.display_order,
    TRUE
FROM
(
    VALUES
    (
        'BOOK_MASTER',
        'Book Master',
        'MASTER',
        '/books',
        'BookOpen',
        1
    ),
    (
        'CATEGORY_MASTER',
        'Category Master',
        'MASTER',
        '/categories',
        'Layers',
        2
    ),
    (
        'AUTHOR_MASTER',
        'Author Master',
        'MASTER',
        '/authors',
        'PenTool',
        3
    ),
    (
        'MEMBER_MASTER',
        'Member Master',
        'MASTER',
        '/members',
        'Contact',
        4
    ),
    (
        'BOOK_ISSUE',
        'Book Issue',
        'TRANSACTIONS',
        '/book-issues',
        'BookUp',
        1
    ),
    (
        'BOOK_RETURN',
        'Book Return',
        'TRANSACTIONS',
        '/book-returns',
        'BookDown',
        2
    ),
    (
        'USER_MANAGEMENT',
        'User Management',
        'ADMINISTRATION',
        '/users',
        'Users',
        1
    ),
    (
        'ROLE_MANAGEMENT',
        'Role Management',
        'ADMINISTRATION',
        '/roles',
        'Shield',
        2
    ),
    (
        'MENU_MANAGEMENT',
        'Menu Management',
        'ADMINISTRATION',
        '/menus',
        'Menu',
        3
    ),
    (
        'PERMISSION_MANAGEMENT',
        'Permission Management',
        'ADMINISTRATION',
        '/permissions',
        'KeyRound',
        4
    ),
    (
        'ACTIVITY_LOGS',
        'Activity Logs',
        'ADMINISTRATION',
        '/activity-logs',
        'History',
        5
    )

) AS child
(
    menu_code,
    menu_name,
    parent_code,
    route_path,
    icon_name,
    display_order
)

INNER JOIN menus parent
    ON parent.menu_code = child.parent_code;
COMMIT;