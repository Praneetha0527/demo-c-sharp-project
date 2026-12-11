INSERT INTO roles(
    role_name,
    description,
    is_active)
VALUES
(
    'Admin',
    'Full system administration and access control',
    TRUE
),
(
    'Librarian',
    'Manage library master data and transactions',
    TRUE
),
(
    'Library Assistant',
    'Assist with authorized library operations',
    TRUE
),
(
    'Viewer',
    'Read-only access to permitted library information',
    TRUE
);