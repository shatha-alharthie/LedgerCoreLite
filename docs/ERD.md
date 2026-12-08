# Database model

```mermaid
erDiagram
 ROLES ||--o{ USERS : assigns
 USERS o|--o{ ACCOUNTS : owns
 USERS ||--o{ TRANSACTIONS : performs
 TRANSACTIONS ||--|{ TRANSACTION_ENTRIES : posts
 ACCOUNTS ||--o{ TRANSACTION_ENTRIES : records
 USERS ||--o{ AUDIT_LOGS : performs
 ROLES {
  tinyint RoleId PK
 varchar Name UK
 }
 USERS {
  int UserId PK
 nvarchar FirstName
 varchar PhoneNumber UK
 varchar PasswordHash
 tinyint RoleId FK
 bit IsActive
 }
 ACCOUNTS {
  int AccountId PK
 char PublicId UK
 int UserId FK
 tinyint AccountType
 decimal Balance
 bit IsFrozen
 }
 TRANSACTIONS {
  bigint TransactionId PK
 int PerformedByUserId FK
 tinyint TransactionType
 decimal Amount
 uniqueidentifier IdempotencyKey UK
 bigint OriginalTransactionId FK
 datetime2 CreatedAt
 }
 TRANSACTION_ENTRIES {
  bigint EntryId PK
 bigint TransactionId FK
 int AccountId FK
 decimal Amount
 datetime2 CreatedAt
 }
 AUDIT_LOGS {
  bigint AuditLogId PK
 int PerformedByUserId FK
 varchar TableName
 bigint RecordId
 varchar ActionType
 datetime2 CreatedAt
 }
```

The cash account is a debit-normal asset; customer accounts are credit-normal liabilities. A positive ledger amount means Debit; a negative amount means Credit. Every financial operation creates exactly two entries in the MVP, whose signed sum is zero. Stored balance is a transactionally maintained projection of the ledger, verified by reconciliation.
