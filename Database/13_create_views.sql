CREATE VIEW book_availability AS
SELECT
    b.book_id,
    b.book_title,
    b.isbn,
    b.total_quantity,
    COUNT(bi.issue_id)::INTEGER AS issued_quantity,
    b.total_quantity -
        COUNT(bi.issue_id)::INTEGER AS available_quantity,
    b.is_active FROM books b LEFT JOIN book_issues bi
    ON b.book_id = bi.book_id
    AND bi.status = 'ISSUED'
GROUP BY
    b.book_id,
    b.book_title,
    b.isbn,
    b.total_quantity,
    b.is_active;

CREATE VIEW book_issue_details AS
SELECT
    bi.issue_id,
    bi.issue_code,
    bi.book_id,
    b.book_title,
    b.isbn,
    bi.member_id,
    m.member_code,
    m.full_name AS member_name,
    bi.issue_date,
    bi.due_date,
    bi.return_date,
    bi.status,
    CASE
        WHEN bi.status = 'RETURNED'
            THEN 'RETURNED'
        WHEN bi.due_date < CURRENT_DATE
            THEN 'OVERDUE'
        ELSE 'ISSUED'
    END AS display_status,
    CASE
        WHEN bi.status = 'ISSUED'
            AND bi.due_date < CURRENT_DATE
            THEN CURRENT_DATE - bi.due_date
        ELSE 0
    END AS overdue_days
FROM book_issues bi
INNER JOIN books b ON bi.book_id = b.book_id
INNER JOIN members m ON bi.member_id = m.member_id;