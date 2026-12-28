SELECT
    DB_NAME() AS 현재DB,
    SUSER_SNAME() AS 로그인계정,
    USER_NAME() AS DB사용자,
    IS_ROLEMEMBER('db_ddladmin') AS DDL관리자여부;