using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Interfaces;
public interface IAuditRepository
{
    Task<IReadOnlyList<LedgerEntryData>> GetLedgerByTransactionAsync(int performedByUserId, long transactionId, CancellationToken ct = default);
    Task<ReconciliationReport> GetReconciliationAsync(int performedByUserId, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLogData>> GetAuditLogsAsync(int performedByUserId, string? tableName = null, long? recordId = null, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
}