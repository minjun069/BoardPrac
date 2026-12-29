INSERT INTO Users (UserName, UserId, UserPassword)
SELECT
    CONCAT(N'user', value),
    CONCAT(N'userId', value),
    '$argon2id$v=19$m=65536,t=3,p=1$kzxZ5+LhvKcmhhbhBaxEsQ$UP96x52xZGIXUxga4V9PqbsLbPM/aqUApAPg4ml5V50' --1234 ÇØ½Ã°ª
FROM GENERATE_SERIES(1, 30);