CREATE TABLE users(user_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username VARCHAR(50) NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL,
    password_hash TEXT NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    must_change_password BOOLEAN NOT NULL DEFAULT TRUE,
    last_login_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ,
    CONSTRAINT chk_users_username CHECK (TRIM(username) <> ''),
    CONSTRAINT chk_users_full_name CHECK (TRIM(full_name) <> ''),
    CONSTRAINT chk_users_email CHECK (TRIM(email) <> ''),
    CONSTRAINT chk_users_password CHECK (TRIM(password_hash) <> '')); 

CREATE UNIQUE INDEX uq_users_username
ON users (LOWER(TRIM(username)));
CREATE UNIQUE INDEX uq_users_email
ON users (LOWER(TRIM(email)));