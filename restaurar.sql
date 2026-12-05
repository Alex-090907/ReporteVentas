USE [master]
RESTORE DATABASE [AdventureWorks2025] FROM  DISK = N'C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup\AdventureWorks2025.bak' WITH  FILE = 1,  NOUNLOAD,  STATS = 5

GO


