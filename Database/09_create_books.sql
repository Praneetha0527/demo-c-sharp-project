CREATE TABLE books(
    book_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    book_title VARCHAR(250) NOT NULL,
    isbn VARCHAR(20) NOT NULL,
    category_id INTEGER NOT NULL,
    author_id INTEGER NOT NULL,
    publisher VARCHAR(150),
    publication_year INTEGER,
    total_quantity INTEGER NOT NULL DEFAULT 1,
    shelf_location VARCHAR(50),
    description VARCHAR(1000),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_by INTEGER NOT NULL,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    updated_by INTEGER,
    updated_at TIMESTAMPTZ,

    CONSTRAINT chk_books_title
        CHECK (TRIM(book_title) <> ''),
    CONSTRAINT chk_books_isbn
        CHECK (TRIM(isbn) <> ''),
    CONSTRAINT chk_books_quantity
        CHECK (total_quantity >= 0),
    CONSTRAINT chk_books_publication_year
        CHECK (publication_year > 0),
    CONSTRAINT fk_books_category
        FOREIGN KEY (category_id)
        REFERENCES categories (category_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_books_author
        FOREIGN KEY (author_id)
        REFERENCES authors (author_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_books_created_by
        FOREIGN KEY (created_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_books_updated_by
        FOREIGN KEY (updated_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT);

CREATE UNIQUE INDEX uq_books_isbn
ON books (UPPER(REGEXP_REPLACE(isbn, '[[:space:]-]', '', 'g')));
CREATE INDEX idx_books_title
ON books (LOWER(book_title));
CREATE INDEX idx_books_category_id
ON books (category_id);
CREATE INDEX idx_books_author_id
ON books (author_id);