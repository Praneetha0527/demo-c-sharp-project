CREATE TABLE authors(
    author_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    author_name VARCHAR(150) NOT NULL,
    nationality VARCHAR(100),
    biography VARCHAR(1000),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_by INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    updated_by INTEGER,
    updated_at TIMESTAMPTZ,

    CONSTRAINT chk_authors_name
        CHECK (TRIM(author_name) <> ''),
    CONSTRAINT fk_authors_created_by
        FOREIGN KEY (created_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_authors_updated_by
        FOREIGN KEY (updated_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT);

CREATE INDEX idx_authors_name
ON authors (LOWER(TRIM(author_name)));