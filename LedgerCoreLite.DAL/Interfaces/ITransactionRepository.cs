using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Interfaces;
public interface ITransactionRepository
{
    Task<TransactionExecutionResult> ExecuteAsync(int performedByUserId, TransactionType transactionType, string? sourcePublicId, string? destinationPublicId, decimal amount, Guid idempotencyKey, CancellationToken ct = default);
    Task<TransactionDetails> GetByIdAsync(int performedByUserId, long transactionId, CancellationToken ct = default);
    Task<IReadOnlyList<AccountStatementEntry>> GetByAccountAsync(int performedByUserId, string publicId, DateTime? fromDate = null, DateTime? toDate = null, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<IReadOnlyList<TransactionAuditData>> GetAllAsync(int performedByUserId, DateTime? fromDate = null, DateTime? toDate = null, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
}