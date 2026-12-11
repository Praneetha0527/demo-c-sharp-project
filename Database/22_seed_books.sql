INSERT INTO books
(
    book_title,
    isbn,
    category_id,
    author_id,
    publisher,
    publication_year,
    total_quantity,
    shelf_location,
    description,
    is_active,
    created_by
)
SELECT
    b.book_title,
    b.isbn,
    c.category_id,
    a.author_id,
    b.publisher,
    b.publication_year,
    b.total_quantity,
    b.shelf_location,
    b.description,
    TRUE,
    u.user_id
FROM
(
    VALUES
    (
        'Clean Code',
        '9780132350884',
        'Technology',
        'Robert C. Martin',
        'Prentice Hall',
        2008,
        10,
        'A-01',
        'A handbook of agile software craftsmanship.'
    ),
    (
        'Clean Architecture',
        '9780134494166',
        'Technology',
        'Robert C. Martin',
        'Pearson',
        2017,
        8,
        'A-02',
        'Principles of software architecture.'
    ),
    (
        'The Clean Coder',
        '9780137081073',
        'Technology',
        'Robert C. Martin',
        'Prentice Hall',
        2011,
        6,
        'A-03',
        'Professional practices for software developers.'
    ),
    (
        'The Pragmatic Programmer',
        '9780135957059',
        'Technology',
        'Andrew Hunt',
        'Addison-Wesley',
        2019,
        7,
        'A-04',
        'Practical approaches to software development.'
    ),
    (
        'Pragmatic Thinking and Learning',
        '9781934356050',
        'Technology',
        'Andrew Hunt',
        'Pragmatic Bookshelf',
        2008,
        5,
        'A-05',
        'Techniques for improving thinking and learning.'
    ),
    (
        'The Alchemist',
        '9780062315007',
        'Fiction',
        'Paulo Coelho',
        'HarperOne',
        2014,
        12,
        'B-01',
        'A journey of dreams and self-discovery.'
    ),
    (
        'Brida',
        '9780061578953',
        'Fiction',
        'Paulo Coelho',
        'HarperOne',
        2008,
        5,
        'B-02',
        'A novel about love and spiritual discovery.'
    ),
    (
        'Harry Potter and the Sorcerers Stone',
        '9780590353427',
        'Fiction',
        'J.K. Rowling',
        'Scholastic',
        1999,
        10,
        'B-03',
        'The first adventure of a young wizard.'
    ),
    (
        'Harry Potter and the Chamber of Secrets',
        '9780439064873',
        'Fiction',
        'J.K. Rowling',
        'Scholastic',
        2000,
        8,
        'B-04',
        'The second adventure in the Harry Potter series.'
    ),
    (
        '1984',
        '9780451524935',
        'Fiction',
        'George Orwell',
        'Signet Classics',
        1961,
        7,
        'B-05',
        'A dystopian novel about surveillance and control.'
    ),
    (
        'Animal Farm',
        '9780451526342',
        'Fiction',
        'George Orwell',
        'Signet Classics',
        1996,
        6,
        'B-06',
        'A political allegory about power and society.'
    ),
    (
        'A Brief History of Time',
        '9780553380163',
        'Science',
        'Stephen Hawking',
        'Bantam',
        1998,
        6,
        'C-01',
        'An introduction to cosmology and the universe.'
    ),
    (
        'The Universe in a Nutshell',
        '9780553802023',
        'Science',
        'Stephen Hawking',
        'Bantam',
        2001,
        5,
        'C-02',
        'An exploration of modern theoretical physics.'
    ),
    (
        'Cosmos',
        '9780345539434',
        'Science',
        'Carl Sagan',
        'Ballantine Books',
        2013,
        7,
        'C-03',
        'An exploration of science and the universe.'
    ),
    (
        'Pale Blue Dot',
        '9780345376596',
        'Science',
        'Carl Sagan',
        'Ballantine Books',
        1997,
        4,
        'C-04',
        'A vision of humanity and space exploration.'
    ),
    (
        'Rich Dad Poor Dad',
        '9781612680194',
        'Business',
        'Robert T. Kiyosaki',
        'Plata Publishing',
        2017,
        10,
        'D-01',
        'An introduction to personal financial education.'
    ),
    (
        'The Effective Executive',
        '9780060833459',
        'Business',
        'Peter F. Drucker',
        'HarperBusiness',
        2006,
        6,
        'D-02',
        'Principles of effective management and leadership.'
    ),
    (
        'Innovation and Entrepreneurship',
        '9780060851132',
        'Business',
        'Peter F. Drucker',
        'HarperBusiness',
        2006,
        5,
        'D-03',
        'Practices of innovation and entrepreneurship.'
    ),
    (
        'Atomic Habits',
        '9780735211292',
        'Self Development',
        'James Clear',
        'Avery',
        2018,
        15,
        'E-01',
        'Practical strategies for building better habits.'
    ),
    (
        'The Pilgrimage',
        '9780061687457',
        'Self Development',
        'Paulo Coelho',
        'HarperOne',
        2008,
        5,
        'E-02',
        'A journey of personal and spiritual discovery.'
    )

) AS b
(
    book_title,
    isbn,
    category_name,
    author_name,
    publisher,
    publication_year,
    total_quantity,
    shelf_location,
    description
)
INNER JOIN categories c
    ON c.category_name = b.category_name
INNER JOIN authors a
    ON a.author_name = b.author_name
CROSS JOIN users u
WHERE u.username = 'admin';