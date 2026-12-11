INSERT INTO categories
(
    category_name,
    description,
    is_active,
    created_by
)
SELECT
    c.category_name,
    c.description,
    TRUE,
    u.user_id
FROM
(
    VALUES
    (
        'Technology',
        'Programming, computers and information technology'
    ),
    (
        'Fiction',
        'Novels and fictional literature'
    ),
    (
        'Science',
        'Physics, chemistry, biology and general science'
    ),
    (
        'Business',
        'Management, finance and entrepreneurship'
    ),
    (
        'Self Development',
        'Personal growth, productivity and motivation'
    )
) AS c(category_name, description)

CROSS JOIN users u
WHERE u.username = 'admin';