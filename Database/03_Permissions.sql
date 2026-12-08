IF DATABASE_PRINCIPAL_ID('LedgerCoreAppRole') IS NULL CREATE ROLE LedgerCoreAppRole;
GO
DENY SELECT,INSERT,UPDATE,DELETE ON SCHEMA::dbo TO LedgerCoreAppRole;
GO
GRANT EXECUTE ON dbo.SP_Users_Create TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Users_GetByPhone TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Users_GetById TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Roles_GetAll TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Accounts_Create TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Accounts_GetByUserId TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Accounts_GetByPublicId TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Accounts_SetFrozen TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Transactions_Execute TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Transactions_GetById TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Transactions_GetByAccount TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Transactions_GetAll TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Ledger_GetByTransaction TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_Reconciliation_GetReport TO LedgerCoreAppRole;
GRANT EXECUTE ON dbo.SP_AuditLogs_GetAll TO LedgerCoreAppRole;
GO
