CREATE TABLE book_issues(
    issue_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    issue_code VARCHAR(30) NOT NULL,
    book_id INTEGER NOT NULL,
    member_id INTEGER NOT NULL,
    issue_date DATE NOT NULL DEFAULT CURRENT_DATE,
    due_date DATE NOT NULL,
    return_date DATE,
    status VARCHAR(20) NOT NULL DEFAULT 'ISSUED',
    issue_remarks VARCHAR(500),
    return_remarks VARCHAR(500),
    issued_by INTEGER NOT NULL,
    returned_by INTEGER,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    updated_by INTEGER,
    updated_at TIMESTAMPTZ,

    CONSTRAINT chk_book_issues_code
        CHECK (TRIM(issue_code) <> ''),
    CONSTRAINT chk_book_issues_status
        CHECK (status IN ('ISSUED', 'RETURNED')),
    CONSTRAINT chk_book_issues_due_date
        CHECK (due_date >= issue_date),
    CONSTRAINT chk_book_issues_return_date
        CHECK (return_date IS NULL OR return_date >= issue_date),
    CONSTRAINT chk_book_issues_return_status
        CHECK ((status = 'ISSUED'AND return_date IS NULL AND returned_by IS NULL)OR
                (status = 'RETURNED'AND return_date IS NOT NULL AND returned_by IS NOT NULL)),
    CONSTRAINT fk_book_issues_book
        FOREIGN KEY (book_id)
        REFERENCES books (book_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_book_issues_member
        FOREIGN KEY (member_id)
        REFERENCES members (member_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_book_issues_issued_by
        FOREIGN KEY (issued_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_book_issues_returned_by
        FOREIGN KEY (returned_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_book_issues_updated_by
        FOREIGN KEY (updated_by)
        REFERENCES users (user_id)
        ON DELETE RESTRICT);

CREATE UNIQUE INDEX uq_book_issues_code
ON book_issues (UPPER(TRIM(issue_code)));
CREATE INDEX idx_book_issues_book_id
ON book_issues (book_id);
CREATE INDEX idx_book_issues_member_id
ON book_issues (member_id);
CREATE INDEX idx_book_issues_status
ON book_issues (status);
CREATE INDEX idx_book_issues_due_date
ON book_issues (due_date)
WHERE status = 'ISSUED';