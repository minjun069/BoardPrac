SELECT
    name AS 제약조건명,
    OBJECT_NAME(parent_object_id) AS 참조하는테이블,
    OBJECT_NAME(referenced_object_id) AS 참조되는테이블
FROM sys.foreign_keys;