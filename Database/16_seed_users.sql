CREATE EXTENSION IF NOT EXISTS pgcrypto;
INSERT INTO users
(
    username,
    full_name,
    email,
    password_hash,
    is_active,
    must_change_password
)
VALUES
(
    'admin',
    'System Administrator',
    'admin@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
),
(
    'admin02',
    'Arun Kumar',
    'admin02@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
),
(
    'librarian01',
    'Priya Sharma',
    'librarian01@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
),
(
    'librarian02',
    'Ravi Kumar',
    'librarian02@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
),
(
    'assistant01',
    'Karthik Raj',
    'assistant01@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
),
(
    'assistant02',
    'Divya Sri',
    'assistant02@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
),
(
    'viewer01',
    'Naveen Kumar',
    'viewer01@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
),
(
    'viewer02',
    'Meena Devi',
    'viewer02@libraryhub.example',
    crypt('Library@123', gen_salt('bf', 12)),
    TRUE,
    TRUE
);