CREATE TABLE roles(role_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    role_name VARCHAR(50) NOT NULL,
    description VARCHAR(250),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ,
    CONSTRAINT chk_roles_name CHECK (TRIM(role_name) <> ''));
CREATE UNIQUE INDEX uq_roles_name
ON roles (LOWER(TRIM(role_name)));