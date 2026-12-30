USE OpsFlowDB;
SELECT *
FROM Tickets
WHERE TicketId = 1;

SELECT *
FROM TicketHistory
WHERE TicketId = 1
ORDER BY ChangedAt DESC;