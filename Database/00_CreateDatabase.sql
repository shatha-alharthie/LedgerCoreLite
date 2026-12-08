-- Run this separately in SSMS only if you need a fresh local database.
USE master;
GO
IF DB_ID('LedgerCoreLiteDB') IS NULL CREATE DATABASE LedgerCoreLiteDB;
GO
USE LedgerCoreLiteDB;
GO
-- Then run 01_Schema.sql (empty database only), 02_Procedures.sql, 03_Permissions.sql.
