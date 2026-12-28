SELECT
    @@SERVERNAME AS ServerName,
    DB_NAME() AS DatabaseName,
    SUSER_SNAME() AS LoginName,
    USER_NAME() AS UserName,
    CONNECTIONPROPERTY('auth_scheme') AS AuthScheme;