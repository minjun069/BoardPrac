CREATE OR ALTER PROCEDURE dbo.usp_LoadPosts
    @Writer NVARCHAR(30) = NULL,
    @Content NVARCHAR(MAX) = NULL,
    @CntPerPage INT = 20,
    @CurPage INT = 1,
    @PostCnt INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. 전체 게시글 수 조회
    SELECT @PostCnt = COUNT(P.PostId)
    FROM dbo.Posts AS P
    INNER JOIN dbo.Users AS U
        ON P.UserIdx = U.UserIdx
    WHERE (@Writer IS NULL OR U.UserName LIKE CONCAT('%', @Writer, '%'))
      AND (@Content IS NULL OR P.PostContent LIKE CONCAT('%', @Content, '%'));

    -- 2. 현재 페이지의 게시글 목록 조회
    SELECT P.PostId, P.PostContent, P.PostDate, U.UserName AS PostWriter
    INTO #PagePosts
    FROM dbo.Posts AS P
    INNER JOIN dbo.Users AS U
        ON P.UserIdx = U.UserIdx
    WHERE (@Writer IS NULL OR U.UserName LIKE CONCAT(N'%', @Writer, N'%'))
      AND (@Content IS NULL OR PostContent LIKE CONCAT(N'%', @Content, N'%'))
    ORDER BY PostId DESC
    OFFSET (CAST(@CntPerPage AS BIGINT) * (@CurPage - 1)) ROWS
    FETCH NEXT @CntPerPage ROWS ONLY;

    --3. 게시글 목록 반환
    SELECT PostId, PostContent, PostDate, PostWriter
    FROM #PagePosts
    ORDER BY PostId DESC

    --3. 게시글 별 댓글목록 조회
    SELECT C.PostId, C.CommentContent, C.CommentDate, U.UserName AS CommentWriter
    FROM Comments AS C
    INNER JOIN Users AS U
        ON C.UserIdx = U.UserIdx
    WHERE C.PostId IN (SELECT PostId FROM #PagePosts)
    ORDER BY C.PostId DESC, C.CommentDate DESC;

END;
GO