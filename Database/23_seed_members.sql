INSERT INTO members
(
    member_code,
    full_name,
    email,
    phone,
    address,
    joined_date,
    is_active,
    created_by
)
SELECT
    m.member_code,
    m.full_name,
    m.email,
    m.phone,
    m.address,
    CURRENT_DATE - m.days_ago,
    m.is_active,
    u.user_id
FROM
(
    VALUES
    (
        'MEM0001',
        'Arjun Kumar',
        'arjun@example.com',
        '0000000001',
        'Tiruppur, Tamil Nadu',
        90,
        TRUE
    ),
    (
        'MEM0002',
        'Sneha Priya',
        'sneha@example.com',
        '0000000002',
        'Coimbatore, Tamil Nadu',
        85,
        TRUE
    ),
    (
        'MEM0003',
        'Vishal Raj',
        'vishal@example.com',
        '0000000003',
        'Erode, Tamil Nadu',
        75,
        TRUE
    ),
    (
        'MEM0004',
        'Keerthana S',
        'keerthana@example.com',
        '0000000004',
        'Salem, Tamil Nadu',
        70,
        TRUE
    ),
    (
        'MEM0005',
        'Sanjay Kumar',
        'sanjay@example.com',
        '0000000005',
        'Tiruppur, Tamil Nadu',
        60,
        TRUE
    ),
    (
        'MEM0006',
        'Nandhini R',
        'nandhini@example.com',
        '0000000006',
        'Coimbatore, Tamil Nadu',
        55,
        TRUE
    ),
    (
        'MEM0007',
        'Praveen M',
        'praveen@example.com',
        'Karur, Tamil Nadu',
        '0000000007',
        45,
        TRUE
    ),
    (
        'MEM0008',
        'Harini Devi',
        'harini@example.com',
        '0000000008',
        'Madurai, Tamil Nadu',
        40,
        TRUE
    ),
    (
        'MEM0009',
        'Ajay Krishna',
        'ajay@example.com',
        '0000000009',
        'Chennai, Tamil Nadu',
        30,
        TRUE
    ),
    (
        'MEM0010',
        'Swetha K',
        'swetha@example.com',
        '0000000010',
        'Trichy, Tamil Nadu',
        20,
        FALSE
    )
) AS m
(
    member_code,
    full_name,
    email,
    phone,
    address,
    days_ago,
    is_active
)
CROSS JOIN users u
WHERE u.username = 'admin';