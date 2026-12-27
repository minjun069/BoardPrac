INSERT INTO Posts (PostWriter, PostContent)
SELECT
    CONCAT('작성자', (value - 1) % 30 + 1),
    CONCAT(
        CHOOSE(
            ABS(CHECKSUM(NEWID()) % 5) + 1,
            N'안녕하세요.',
            N'질문이 있습니다.',
            N'공지사항입니다.',
            N'오늘 날씨가 좋네요.',
            N'게시판 테스트입니다.'
        ),
        ' ',
        value
    )
FROM GENERATE_SERIES(1, 1000);