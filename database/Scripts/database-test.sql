USE OpsFlowDB;

SELECT
    DB_NAME() AS DatabaseName,
    COUNT(*) AS TotalUsers
FROM dbo.Users;