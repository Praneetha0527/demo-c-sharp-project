CREATE TABLE categories(
    category_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    category_name VARCHAR(100) NOT NULL,
    description VARCHAR(500),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_by INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    updated_by INTEGER,
    updated_at TIMESTAMPTZ,
    
    CONSTRAINT chk_categories_name
        CHECK (TRIM(category_name) <> ''),
    CONSTRAINT fk_categories_created_by
        FOREIGN KEY (created_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_categories_updated_by
        FOREIGN KEY (updated_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT);
CREATE UNIQUE INDEX uq_categories_name
ON categories (LOWER(TRIM(category_name)));