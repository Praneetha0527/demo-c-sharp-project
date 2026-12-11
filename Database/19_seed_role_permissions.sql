BEGIN;
INSERT INTO role_permissions
(
    role_id,
    menu_id,
    can_new,
    can_modify,
    can_view,
    can_view_audit
)
SELECT
    r.role_id,
    m.menu_id,

    CASE
        WHEN m.route_path IS NOT NULL
         AND m.menu_code NOT IN
             ('DASHBOARD', 'ACTIVITY_LOGS')
        THEN TRUE
        ELSE FALSE
    END,

    CASE
        WHEN m.route_path IS NOT NULL
         AND m.menu_code NOT IN
             ('DASHBOARD', 'BOOK_RETURN', 'ACTIVITY_LOGS')
        THEN TRUE
        ELSE FALSE
    END,
    TRUE,
    CASE
        WHEN m.route_path IS NOT NULL
         AND m.menu_code NOT IN
             ('DASHBOARD', 'ACTIVITY_LOGS')
        THEN TRUE
        ELSE FALSE
    END
FROM roles r
CROSS JOIN menus m
WHERE r.role_name = 'Admin';

INSERT INTO role_permissions
(
    role_id,
    menu_id,
    can_new,
    can_modify,
    can_view,
    can_view_audit
)
SELECT
    r.role_id,
    m.menu_id,
    m.menu_code IN
    (
        'BOOK_MASTER',
        'CATEGORY_MASTER',
        'AUTHOR_MASTER',
        'MEMBER_MASTER',
        'BOOK_ISSUE',
        'BOOK_RETURN'
    ),
    m.menu_code IN
    (
        'BOOK_MASTER',
        'CATEGORY_MASTER',
        'AUTHOR_MASTER',
        'MEMBER_MASTER',
        'BOOK_ISSUE'
    ),
    TRUE,
    FALSE
FROM roles r
CROSS JOIN menus m
WHERE r.role_name = 'Librarian'
AND m.menu_code IN
(
    'DASHBOARD',
    'MASTER',
    'TRANSACTIONS',
    'BOOK_MASTER',
    'CATEGORY_MASTER',
    'AUTHOR_MASTER',
    'MEMBER_MASTER',
    'BOOK_ISSUE',
    'BOOK_RETURN'
);
INSERT INTO role_permissions
(
    role_id,
    menu_id,
    can_new,
    can_modify,
    can_view,
    can_view_audit
)
SELECT
    r.role_id,
    m.menu_id,
    m.menu_code IN
    (
        'BOOK_MASTER',
        'CATEGORY_MASTER',
        'AUTHOR_MASTER',
        'MEMBER_MASTER',
        'BOOK_ISSUE',
        'BOOK_RETURN'
    ),
    FALSE,
    TRUE,
    FALSE
FROM roles r
CROSS JOIN menus m
WHERE r.role_name = 'Library Assistant'
AND m.menu_code IN
(
    'DASHBOARD',
    'MASTER',
    'TRANSACTIONS',
    'BOOK_MASTER',
    'CATEGORY_MASTER',
    'AUTHOR_MASTER',
    'MEMBER_MASTER',
    'BOOK_ISSUE',
    'BOOK_RETURN'
);

INSERT INTO role_permissions
(
    role_id,
    menu_id,
    can_new,
    can_modify,
    can_view,
    can_view_audit
)
SELECT
    r.role_id,
    m.menu_id,
    FALSE,
    FALSE,
    TRUE,
    FALSE
FROM roles r
CROSS JOIN menus m
WHERE r.role_name = 'Viewer'
AND m.menu_code IN
(
    'DASHBOARD',
    'MASTER',
    'TRANSACTIONS',
    'BOOK_MASTER',
    'CATEGORY_MASTER',
    'AUTHOR_MASTER',
    'MEMBER_MASTER',
    'BOOK_ISSUE',
    'BOOK_RETURN'
);
COMMIT;