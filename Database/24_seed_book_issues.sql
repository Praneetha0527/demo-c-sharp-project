INSERT INTO book_issues
(
    issue_code,
    book_id,
    member_id,
    issue_date,
    due_date,
    return_date,
    status,
    issue_remarks,
    return_remarks,
    issued_by,
    returned_by
)
SELECT
    t.issue_code,
    b.book_id,
    m.member_id,
    CURRENT_DATE - t.issue_days_ago,
    CURRENT_DATE + t.due_offset,
    CURRENT_DATE - t.return_days_ago,
    t.status,
    t.issue_remarks,
    t.return_remarks,
    iu.user_id,
    ru.user_id
FROM
(
    VALUES

    -- CURRENTLY ISSUED (4)

    (
        'ISS0001',
        '9780132350884',
        'MEM0001',
        3, 11, NULL::INTEGER,
        'ISSUED',
        'Book issued in good condition.',
        NULL,
        'librarian01',
        NULL
    ),
    (
        'ISS0002',
        '9780735211292',
        'MEM0002',
        5, 9, NULL,
        'ISSUED',
        'Book issued in good condition.',
        NULL,
        'librarian02',
        NULL
    ),
    (
        'ISS0003',
        '9780062315007',
        'MEM0003',
        2, 12, NULL,
        'ISSUED',
        'Book issued in good condition.',
        NULL,
        'assistant01',
        NULL
    ),
    (
        'ISS0004',
        '9780132350884',
        'MEM0004',
        1, 13, NULL,
        'ISSUED',
        'Book issued in good condition.',
        NULL,
        'assistant02',
        NULL
    ),

    -- OVERDUE (2)

    (
        'ISS0005',
        '9780134494166',
        'MEM0005',
        20, -6, NULL,
        'ISSUED',
        'Book issued in good condition.',
        NULL,
        'librarian01',
        NULL
    ),
    (
        'ISS0006',
        '9781612680194',
        'MEM0006',
        18, -4, NULL,
        'ISSUED',
        'Book issued in good condition.',
        NULL,
        'librarian02',
        NULL
    ),

    -- RETURNED (4)

    (
        'ISS0007',
        '9780451524935',
        'MEM0007',
        25, -11, 15,
        'RETURNED',
        'Book issued in good condition.',
        'Returned in good condition.',
        'librarian01',
        'librarian02'
    ),
    (
        'ISS0008',
        '9780553380163',
        'MEM0008',
        22, -8, 10,
        'RETURNED',
        'Book issued in good condition.',
        'Returned in good condition.',
        'assistant01',
        'librarian01'
    ),
    (
        'ISS0009',
        '9780735211292',
        'MEM0009',
        20, -6, 3,
        'RETURNED',
        'Book issued in good condition.',
        'Returned after the due date.',
        'librarian02',
        'assistant02'
    ),
    (
        'ISS0010',
        '9780132350884',
        'MEM0001',
        30, -16, 18,
        'RETURNED',
        'Book issued in good condition.',
        'Returned in good condition.',
        'librarian01',
        'librarian01'
    )

) AS t
(
    issue_code,
    isbn,
    member_code,
    issue_days_ago,
    due_offset,
    return_days_ago,
    status,
    issue_remarks,
    return_remarks,
    issued_username,
    returned_username
)

INNER JOIN books b
    ON b.isbn = t.isbn

INNER JOIN members m
    ON m.member_code = t.member_code

INNER JOIN users iu
    ON iu.username = t.issued_username

LEFT JOIN users ru
    ON ru.username = t.returned_username;