-- =============================================
-- Project  : LibraryHub
-- File     : 25_verify_database.sql
-- Purpose  : Final Database Verification
-- =============================================


-- 1. VERIFY ALL TABLES

SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
    AND table_type = 'BASE TABLE'
ORDER BY table_name;


-- 2. VERIFY ALL VIEWS

SELECT table_name AS view_name
FROM information_schema.views
WHERE table_schema = 'public'
ORDER BY table_name;


-- 3. VERIFY TABLE RECORD COUNTS

SELECT 'roles' AS table_name, COUNT(*) AS total FROM roles
UNION ALL
SELECT 'users', COUNT(*) FROM users
UNION ALL
SELECT 'user_roles', COUNT(*) FROM user_roles
UNION ALL
SELECT 'menus', COUNT(*) FROM menus
UNION ALL
SELECT 'role_permissions', COUNT(*) FROM role_permissions
UNION ALL
SELECT 'categories', COUNT(*) FROM categories
UNION ALL
SELECT 'authors', COUNT(*) FROM authors
UNION ALL
SELECT 'books', COUNT(*) FROM books
UNION ALL
SELECT 'members', COUNT(*) FROM members
UNION ALL
SELECT 'book_issues', COUNT(*) FROM book_issues
UNION ALL
SELECT 'audit_logs', COUNT(*) FROM audit_logs;


-- 4. VERIFY USER ROLE ASSIGNMENTS

SELECT
    u.user_id,
    u.username,
    u.full_name,
    r.role_name,
    u.is_active,
    u.must_change_password
FROM users u
INNER JOIN user_roles ur
    ON u.user_id = ur.user_id
INNER JOIN roles r
    ON ur.role_id = r.role_id
ORDER BY u.user_id;


-- 5. VERIFY ROLE PERMISSION COUNTS

SELECT
    r.role_name,
    COUNT(rp.menu_id) AS total_permissions
FROM roles r
LEFT JOIN role_permissions rp
    ON r.role_id = rp.role_id
GROUP BY r.role_id, r.role_name
ORDER BY r.role_id;


-- 6. VERIFY BOOK MASTER PERMISSIONS

SELECT
    r.role_name,
    m.menu_name,
    rp.can_new,
    rp.can_modify,
    rp.can_view,
    rp.can_view_audit
FROM role_permissions rp
INNER JOIN roles r
    ON rp.role_id = r.role_id
INNER JOIN menus m
    ON rp.menu_id = m.menu_id
WHERE m.menu_code = 'BOOK_MASTER'
ORDER BY r.role_id;


-- 7. VERIFY PRIMARY AND FOREIGN KEYS

SELECT
    table_name,
    constraint_name,
    constraint_type
FROM information_schema.table_constraints
WHERE table_schema = 'public'
    AND constraint_type IN
        ('PRIMARY KEY', 'FOREIGN KEY')
ORDER BY table_name, constraint_type;


-- 8. VERIFY CONSTRAINT COUNTS

SELECT
    constraint_type,
    COUNT(*) AS total
FROM information_schema.table_constraints
WHERE table_schema = 'public'
    AND constraint_type IN
        ('PRIMARY KEY', 'FOREIGN KEY')
GROUP BY constraint_type;


-- 9. CHECK NEGATIVE AVAILABLE STOCK

SELECT *
FROM book_availability
WHERE available_quantity < 0;


-- 10. CHECK INVALID TRANSACTION DATES

SELECT *
FROM book_issues
WHERE due_date < issue_date
    OR return_date < issue_date;


-- 11. CHECK INVALID RETURN STATUS

SELECT *
FROM book_issues
WHERE
    (
        status = 'ISSUED'
        AND (
            return_date IS NOT NULL
            OR returned_by IS NOT NULL
        )
    )
    OR
    (
        status = 'RETURNED'
        AND (
            return_date IS NULL
            OR returned_by IS NULL
        )
    );


-- 12. CHECK USERS WITHOUT ROLES

SELECT
    u.user_id,
    u.username
FROM users u
LEFT JOIN user_roles ur
    ON u.user_id = ur.user_id
WHERE ur.user_id IS NULL;


-- 13. CHECK INVALID PERMISSIONS

SELECT *
FROM role_permissions
WHERE can_view = FALSE
    AND (
        can_new = TRUE
        OR can_modify = TRUE
        OR can_view_audit = TRUE
    );


-- 14. VERIFY MEMBER CONTACT DETAILS

SELECT
    member_code,
    phone,
    address
FROM members
WHERE member_code = 'MEM0007';


-- 15. VERIFY BOOK AVAILABILITY

SELECT *
FROM book_availability
ORDER BY book_id;


-- 16. VERIFY BOOK ISSUE DETAILS

SELECT *
FROM book_issue_details
ORDER BY issue_code;


-- 17. VERIFY TRANSACTION STATUS COUNTS

SELECT
    display_status,
    COUNT(*) AS total
FROM book_issue_details
GROUP BY display_status
ORDER BY display_status;


-- 18. VERIFY DASHBOARD STATISTICS

SELECT
    (SELECT COUNT(*) FROM books)
        AS total_books,

    (SELECT SUM(total_quantity) FROM books)
        AS total_copies,

    (SELECT SUM(available_quantity)
        FROM book_availability)
        AS available_copies,

    (SELECT COUNT(*) FROM members)
        AS total_members,

    (SELECT COUNT(*) FROM members
        WHERE is_active = TRUE)
        AS active_members,

    (SELECT COUNT(*) FROM book_issues
        WHERE status = 'ISSUED')
        AS borrowed_books,

    (SELECT COUNT(*) FROM book_issue_details
        WHERE display_status = 'OVERDUE')
        AS overdue_books,

    (SELECT COUNT(*) FROM book_issues
        WHERE status = 'RETURNED')
        AS returned_books;


-- 19. VERIFY AUDIT LOGS

SELECT COUNT(*) AS total_audit_logs
FROM audit_logs;
-- =============================================
-- END OF DATABASE VERIFICATION
-- =============================================