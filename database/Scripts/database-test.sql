USE OpsFlowDB;
SELECT
    u.UserId,
    u.FullName,
    u.Email,
    r.RoleName
FROM Users u
INNER JOIN UserRoles ur ON u.UserId = ur.UserId
INNER JOIN Roles r ON ur.RoleId = r.RoleId
ORDER BY u.UserId;