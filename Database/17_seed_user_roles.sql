INSERT INTO user_roles
(
    user_id,
    role_id
)
SELECT
    u.user_id,
    r.role_id
FROM
(
    VALUES
        ('admin', 'Admin'),
        ('admin02', 'Admin'),
        ('librarian01', 'Librarian'),
        ('librarian02', 'Librarian'),
        ('assistant01', 'Library Assistant'),
        ('assistant02', 'Library Assistant'),
        ('viewer01', 'Viewer'),
        ('viewer02', 'Viewer')
) AS mapping(username, role_name)

INNER JOIN users u
    ON u.username = mapping.username

INNER JOIN roles r
    ON r.role_name = mapping.role_name;