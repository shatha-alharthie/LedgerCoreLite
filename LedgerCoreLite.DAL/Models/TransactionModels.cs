namespace LedgerCoreLite.DAL.Models;
public enum TransactionType:byte { Deposit=1,Withdrawal=2,Transfer=3 }
public sealed record TransactionExecutionResult(long TransactionId,bool IsReplay);
public sealed record TransactionData(long TransactionId,TransactionType TransactionType,decimal Amount,DateTime CreatedAt);
public sealed record TransactionEntrySummary(string PublicId,decimal LedgerAmount,decimal BalanceChange,DateTime CreatedAt);
public sealed record TransactionDetails(TransactionData Transaction,IReadOnlyList<TransactionEntrySummary> Entries);
public sealed record AccountStatementEntry(long TransactionId,TransactionType TransactionType,decimal TransactionAmount,decimal LedgerAmount,decimal BalanceChange,DateTime CreatedAt);
public sealed record TransactionAuditData(long TransactionId,TransactionType TransactionType,decimal Amount,int PerformedByUserId,DateTime CreatedAt);