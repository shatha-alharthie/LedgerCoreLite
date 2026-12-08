using LedgerCoreLite.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LedgerCoreLite.API.Controllers;
[Route("api/audit"),Authorize(Roles="Auditor")]
public sealed class AuditController(AuditService audit):ApiControllerBase
{
 [HttpGet("reconciliation")] public async Task<IActionResult> Reconcile(CancellationToken ct)=>Ok(await audit.ReconcileAsync(ActorId,ct));
 [HttpGet("ledger/{id:long}")] public async Task<IActionResult> Ledger(long id,CancellationToken ct)=>Ok(await audit.LedgerAsync(ActorId,id,ct));
 [HttpGet("logs")] public async Task<IActionResult> Logs(string? tableName=null,long? recordId=null,int pageNumber=1,int pageSize=20,CancellationToken ct=default)=>Ok(await audit.LogsAsync(ActorId,tableName,recordId,pageNumber,pageSize,ct));
}
