namespace LedgerCoreLite.DAL.Models;
public sealed record LedgerEntryData(long EntryId,long TransactionId,string PublicId,byte AccountType,decimal Amount,string EntryType,DateTime CreatedAt);
public sealed record AuditLogData(long AuditLogId,int PerformedByUserId,string PerformedBy,string TableName,long RecordId,string ActionType,DateTime CreatedAt);
public sealed record AccountReconciliationData(int AccountId,string PublicId,byte AccountType,decimal StoredBalance,decimal CalculatedBalance,decimal Difference,bool IsBalanced);
public sealed record UnbalancedTransactionData(long TransactionId,int EntryCount,decimal LedgerTotal);
public sealed record ReconciliationReport(IReadOnlyList<AccountReconciliationData> Accounts,IReadOnlyList<UnbalancedTransactionData> UnbalancedTransactions);