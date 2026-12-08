using LedgerCoreLite.API.Contracts;
using LedgerCoreLite.BLL.Services;
using LedgerCoreLite.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LedgerCoreLite.API.Controllers;
[Route("api/transactions"),Authorize]
public sealed class TransactionsController(TransactionService tx):ApiControllerBase
{
 private IActionResult Result(TransactionExecutionResult r)=>StatusCode(r.IsReplay?200:201,r);
 [HttpPost("deposit"),Authorize(Roles="FinancialOfficer")]
 public async Task<IActionResult> Deposit(CashRequest r,[FromHeader(Name="Idempotency-Key")]string? key,CancellationToken ct)=>Result(await tx.DepositAsync(ActorId,r.PublicId,r.Amount,RequestKey(key),ct));
 [HttpPost("withdraw"),Authorize(Roles="FinancialOfficer")]
 public async Task<IActionResult> Withdraw(CashRequest r,[FromHeader(Name="Idempotency-Key")]string? key,CancellationToken ct)=>Result(await tx.WithdrawAsync(ActorId,r.PublicId,r.Amount,RequestKey(key),ct));
 [HttpPost("transfer"),Authorize(Roles="Customer")]
 public async Task<IActionResult> Transfer(TransferRequest r,[FromHeader(Name="Idempotency-Key")]string? key,CancellationToken ct)=>Result(await tx.TransferAsync(ActorId,r.SourcePublicId,r.DestinationPublicId,r.Amount,RequestKey(key),ct));
 [HttpGet("{id:long}"),Authorize(Roles="Customer,FinancialOfficer,Auditor")]
 public async Task<IActionResult> Get(long id,CancellationToken ct)=>Ok(await tx.GetAsync(ActorId,id,ct));
 [HttpGet,Authorize(Roles="Auditor")]
 public async Task<IActionResult> All([FromQuery]DateTime? fromDate=null,[FromQuery]DateTime? toDate=null,[FromQuery]int pageNumber=1,[FromQuery]int pageSize=20,CancellationToken ct=default)=>Ok(await tx.AllAsync(ActorId,fromDate,toDate,pageNumber,pageSize,ct));
}
