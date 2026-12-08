using System.Data;
using LedgerCoreLite.DAL.Infrastructure;
using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Repositories;
public sealed class TransactionRepository(LedgerDb db): ITransactionRepository
{
    private readonly LedgerDb _db=db;
    public async Task<TransactionExecutionResult> ExecuteAsync(int performedByUserId, TransactionType transactionType, string? sourcePublicId, string? destinationPublicId, decimal amount, Guid idempotencyKey, CancellationToken ct = default)
        => (await _db.QueryAsync("dbo.SP_Transactions_Execute", r => new TransactionExecutionResult(r.GetInt64(0),r.GetBoolean(1)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Byte("@TransactionType", (byte)transactionType), SqlParams.Account("@SourcePublicId", sourcePublicId), SqlParams.Account("@DestinationPublicId", destinationPublicId), SqlParams.Money("@Amount", amount), SqlParams.Key("@IdempotencyKey", idempotencyKey))).Single();

    public async Task<TransactionDetails> GetByIdAsync(int performedByUserId, long transactionId, CancellationToken ct = default)
        { var result = await _db.QueryTwoAsync("dbo.SP_Transactions_GetById", r => new TransactionData(r.GetInt64(0),(TransactionType)r.GetByte(1),r.GetDecimal(2),LedgerDb.ReadUtc(r,3)), r => new TransactionEntrySummary(r.GetString(0),r.GetDecimal(1),r.GetDecimal(2),LedgerDb.ReadUtc(r,3)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Long("@TransactionId", transactionId)); return new TransactionDetails(result.First.Single(), result.Second); }

    public Task<IReadOnlyList<AccountStatementEntry>> GetByAccountAsync(int performedByUserId, string publicId, DateTime? fromDate = null, DateTime? toDate = null, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
        => _db.QueryAsync("dbo.SP_Transactions_GetByAccount", r => new AccountStatementEntry(r.GetInt64(0),(TransactionType)r.GetByte(1),r.GetDecimal(2),r.GetDecimal(3),r.GetDecimal(4),LedgerDb.ReadUtc(r,5)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Account("@PublicId", publicId), SqlParams.Date("@FromDate", fromDate), SqlParams.Date("@ToDate", toDate), SqlParams.Int("@PageNumber", pageNumber), SqlParams.Int("@PageSize", pageSize));

    public Task<IReadOnlyList<TransactionAuditData>> GetAllAsync(int performedByUserId, DateTime? fromDate = null, DateTime? toDate = null, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
        => _db.QueryAsync("dbo.SP_Transactions_GetAll", r => new TransactionAuditData(r.GetInt64(0),(TransactionType)r.GetByte(1),r.GetDecimal(2),r.GetInt32(3),LedgerDb.ReadUtc(r,4)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Date("@FromDate", fromDate), SqlParams.Date("@ToDate", toDate), SqlParams.Int("@PageNumber", pageNumber), SqlParams.Int("@PageSize", pageSize));

}