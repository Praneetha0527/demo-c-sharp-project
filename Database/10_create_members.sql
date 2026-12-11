CREATE TABLE members(
    member_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    member_code VARCHAR(20) NOT NULL,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(150),
    phone VARCHAR(20) NOT NULL,
    address VARCHAR(500),
    joined_date DATE NOT NULL DEFAULT CURRENT_DATE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_by INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    updated_by INTEGER,
    updated_at TIMESTAMPTZ,
    
    CONSTRAINT chk_members_code
        CHECK (TRIM(member_code) <> ''),
    CONSTRAINT chk_members_name
        CHECK (TRIM(full_name) <> ''),
    CONSTRAINT chk_members_phone
        CHECK (TRIM(phone) <> ''),
    CONSTRAINT chk_members_email
        CHECK (email IS NULL OR TRIM(email) <> ''),
    CONSTRAINT fk_members_created_by
        FOREIGN KEY (created_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_members_updated_by
        FOREIGN KEY (updated_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT);

CREATE UNIQUE INDEX uq_members_code
ON members (UPPER(TRIM(member_code)));
CREATE INDEX idx_members_name
ON members (LOWER(full_name));
CREATE INDEX idx_members_phone
ON members (phone);