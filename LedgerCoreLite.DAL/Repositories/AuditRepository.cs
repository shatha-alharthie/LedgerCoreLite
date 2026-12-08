using System.Data;
using LedgerCoreLite.DAL.Infrastructure;
using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Repositories;
public sealed class AuditRepository(LedgerDb db): IAuditRepository
{
    private readonly LedgerDb _db=db;
    public Task<IReadOnlyList<LedgerEntryData>> GetLedgerByTransactionAsync(int performedByUserId, long transactionId, CancellationToken ct = default)
        => _db.QueryAsync("dbo.SP_Ledger_GetByTransaction", r => new LedgerEntryData(r.GetInt64(0),r.GetInt64(1),r.GetString(2),r.GetByte(3),r.GetDecimal(4),r.GetString(5),LedgerDb.ReadUtc(r,6)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Long("@TransactionId", transactionId));

    public async Task<ReconciliationReport> GetReconciliationAsync(int performedByUserId, CancellationToken ct = default)
        { var result = await _db.QueryTwoAsync("dbo.SP_Reconciliation_GetReport", r => new AccountReconciliationData(r.GetInt32(0),r.GetString(1),r.GetByte(2),r.GetDecimal(3),r.GetDecimal(4),r.GetDecimal(5),r.GetBoolean(6)), r => new UnbalancedTransactionData(r.GetInt64(0),r.GetInt32(1),r.GetDecimal(2)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId)); return new ReconciliationReport(result.First,result.Second); }

    public Task<IReadOnlyList<AuditLogData>> GetAuditLogsAsync(int performedByUserId, string? tableName = null, long? recordId = null, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
        => _db.QueryAsync("dbo.SP_AuditLogs_GetAll", r => new AuditLogData(r.GetInt64(0),r.GetInt32(1),r.GetString(2),r.GetString(3),r.GetInt64(4),r.GetString(5),LedgerDb.ReadUtc(r,6)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Text("@TableName", tableName, 128), SqlParams.Long("@RecordId", recordId), SqlParams.Int("@PageNumber", pageNumber), SqlParams.Int("@PageSize", pageSize));

}