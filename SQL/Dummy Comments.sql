INSERT INTO Comments (UserIdx, CommentContent, PostId)
SELECT
    value,
    CONCAT(N'comment', value+30), -- value로 한번 실행, value+30 으로 한 번 실행
    value-2
FROM GENERATE_SERIES(3, 32);