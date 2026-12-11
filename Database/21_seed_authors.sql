INSERT INTO authors
(
    author_name,
    nationality,
    biography,
    is_active,
    created_by
)
SELECT
    a.author_name,
    a.nationality,
    a.biography,
    TRUE,
    u.user_id
FROM
(
    VALUES
    (
        'Robert C. Martin',
        'American',
        'Software engineer and author known for clean code and software architecture.'
    ),
    (
        'Andrew Hunt',
        'American',
        'Software developer and author known for pragmatic programming.'
    ),
    (
        'James Clear',
        'American',
        'Author known for writing about habits and personal development.'
    ),
    (
        'Paulo Coelho',
        'Brazilian',
        'Novelist known for philosophical and inspirational fiction.'
    ),
    (
        'J.K. Rowling',
        'British',
        'Author best known for the Harry Potter series.'
    ),
    (
        'George Orwell',
        'British',
        'Novelist and essayist known for political and social commentary.'
    ),
    (
        'Stephen Hawking',
        'British',
        'Theoretical physicist and author of popular science books.'
    ),
    (
        'Carl Sagan',
        'American',
        'Astronomer and author known for science communication.'
    ),
    (
        'Robert T. Kiyosaki',
        'American',
        'Author known for personal finance and financial education.'
    ),
    (
        'Peter F. Drucker',
        'Austrian-American',
        'Author and consultant known for modern management principles.'
    )
) AS a(author_name, nationality, biography)
CROSS JOIN users u
WHERE u.username = 'admin';