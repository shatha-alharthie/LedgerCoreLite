-- Run in a NEW empty database, not master or an existing LedgerCoreLiteDB.
CREATE TABLE dbo.Roles(RoleId tinyint IDENTITY PRIMARY KEY, Name varchar(30) NOT NULL UNIQUE CHECK(Name IN ('Customer','FinancialOfficer','Auditor')));
CREATE TABLE dbo.Users(UserId int IDENTITY PRIMARY KEY, FirstName nvarchar(100) NOT NULL, PhoneNumber varchar(20) NOT NULL UNIQUE, PasswordHash varchar(255) NOT NULL, RoleId tinyint NOT NULL REFERENCES dbo.Roles(RoleId), IsActive bit NOT NULL DEFAULT 1);
CREATE TABLE dbo.Accounts(AccountId int IDENTITY PRIMARY KEY, PublicId char(6) NOT NULL UNIQUE, UserId int NULL REFERENCES dbo.Users(UserId), AccountType tinyint NOT NULL CHECK(AccountType IN (1,2)), Balance decimal(12,2) NOT NULL DEFAULT 0 CHECK(Balance>=0), IsFrozen bit NOT NULL DEFAULT 0,
 CONSTRAINT CK_Accounts_Ownership CHECK((AccountType=1 AND UserId IS NOT NULL) OR (AccountType=2 AND UserId IS NULL)),
 CONSTRAINT CK_Accounts_PublicId CHECK(LEN(PublicId)=6 AND PublicId COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%'));
CREATE TABLE dbo.Transactions(TransactionId bigint IDENTITY PRIMARY KEY, PerformedByUserId int NOT NULL REFERENCES dbo.Users(UserId), TransactionType tinyint NOT NULL CHECK(TransactionType IN (1,2,3,4)), Amount decimal(12,2) NOT NULL CHECK(Amount>0), IdempotencyKey uniqueidentifier NOT NULL UNIQUE, OriginalTransactionId bigint NULL REFERENCES dbo.Transactions(TransactionId), CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
 CONSTRAINT CK_Transactions_Reversal CHECK((TransactionType=4 AND OriginalTransactionId IS NOT NULL) OR (TransactionType IN (1,2,3) AND OriginalTransactionId IS NULL)), CONSTRAINT CK_Transactions_NoSelfReference CHECK(OriginalTransactionId IS NULL OR OriginalTransactionId<>TransactionId));
CREATE TABLE dbo.TransactionEntries(EntryId bigint IDENTITY PRIMARY KEY, TransactionId bigint NOT NULL REFERENCES dbo.Transactions(TransactionId), AccountId int NOT NULL REFERENCES dbo.Accounts(AccountId), Amount decimal(12,2) NOT NULL CHECK(Amount<>0), CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(), UNIQUE(TransactionId,AccountId));
CREATE TABLE dbo.AuditLogs(AuditLogId bigint IDENTITY PRIMARY KEY, PerformedByUserId int NOT NULL REFERENCES dbo.Users(UserId), TableName varchar(128) NOT NULL, RecordId bigint NOT NULL, ActionType varchar(50) NOT NULL, CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME());
CREATE UNIQUE INDEX UX_Accounts_InternalAccount ON dbo.Accounts(AccountType) WHERE AccountType=2;
CREATE UNIQUE INDEX UX_Transactions_OriginalTransactionId ON dbo.Transactions(OriginalTransactionId) WHERE OriginalTransactionId IS NOT NULL;
CREATE INDEX IX_Users_RoleId ON dbo.Users(RoleId);
CREATE INDEX IX_Accounts_UserId ON dbo.Accounts(UserId);
CREATE INDEX IX_Transactions_User_CreatedAt ON dbo.Transactions(PerformedByUserId,CreatedAt DESC);
CREATE INDEX IX_Transactions_CreatedAt ON dbo.Transactions(CreatedAt DESC,TransactionId DESC);
CREATE INDEX IX_TransactionEntries_Account_CreatedAt ON dbo.TransactionEntries(AccountId,CreatedAt DESC,EntryId DESC) INCLUDE(TransactionId,Amount);
CREATE INDEX IX_AuditLogs_Record ON dbo.AuditLogs(TableName,RecordId,CreatedAt DESC);
GO
CREATE OR ALTER TRIGGER dbo.TR_Transactions_Immutable ON dbo.Transactions AFTER UPDATE,DELETE AS
BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM deleted) THROW 51001,'Financial transactions cannot be modified or deleted.',1; END;
GO
CREATE OR ALTER TRIGGER dbo.TR_TransactionEntries_Immutable ON dbo.TransactionEntries AFTER UPDATE,DELETE AS
BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM deleted) THROW 51002,'Ledger entries cannot be modified or deleted.',1; END;
GO
CREATE OR ALTER TRIGGER dbo.TR_AuditLogs_Immutable ON dbo.AuditLogs AFTER UPDATE,DELETE AS
BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM deleted) THROW 51003,'Audit logs cannot be modified or deleted.',1; END;
GO
INSERT dbo.Roles(Name) VALUES('Customer'),('FinancialOfficer'),('Auditor');
INSERT dbo.Accounts(PublicId,AccountType) VALUES('000001',2);
GO
