INSERT INTO Posts (UserIdx, PostContent)
SELECT
    value,
    CONCAT(N'postcontent', value)
FROM GENERATE_SERIES(1, 30);