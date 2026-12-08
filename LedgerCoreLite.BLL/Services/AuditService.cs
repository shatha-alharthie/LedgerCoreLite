using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.BLL.Services;
public sealed class AuditService(IAuditRepository audit)
{
    public Task<ReconciliationReport> ReconcileAsync(int actor,CancellationToken ct)=>audit.GetReconciliationAsync(actor,ct);
    public Task<IReadOnlyList<LedgerEntryData>> LedgerAsync(int actor,long id,CancellationToken ct)
    { Validation.Id(id); return audit.GetLedgerByTransactionAsync(actor,id,ct); }
    public Task<IReadOnlyList<AuditLogData>> LogsAsync(int actor,string? table,long? record,int page,int size,CancellationToken ct)
    { Validation.Page(page,size); if(table?.Length>128 || (record.HasValue && record<=0)) throw new BusinessException(Failure.Invalid,"Invalid filter."); return audit.GetAuditLogsAsync(actor,table,record,page,size,ct); }
}
