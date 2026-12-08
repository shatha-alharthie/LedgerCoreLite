using LedgerCoreLite.API.Contracts;
using LedgerCoreLite.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LedgerCoreLite.API.Controllers;
[Route("api/accounts"),Authorize]
public sealed class AccountsController(AccountService accounts,TransactionService tx):ApiControllerBase
{
 [HttpPost,Authorize(Roles="FinancialOfficer")]
 public async Task<IActionResult> Create(CreateAccountRequest r,CancellationToken ct)=>StatusCode(201,await accounts.CreateAsync(ActorId,r.CustomerUserId,ct));
 [HttpGet("mine"),Authorize(Roles="Customer")]
 public async Task<IActionResult> Mine(CancellationToken ct)=>Ok(await accounts.MineAsync(ActorId,ct));
 [HttpGet("{publicId}"),Authorize(Roles="Customer,FinancialOfficer")]
 public async Task<IActionResult> Get(string publicId,CancellationToken ct)=>Ok(await accounts.GetAsync(ActorId,publicId,ct));
 [HttpPatch("{publicId}/freeze"),Authorize(Roles="FinancialOfficer")]
 public async Task<IActionResult> Freeze(string publicId,FreezeRequest r,CancellationToken ct){await accounts.FreezeAsync(ActorId,publicId,r.IsFrozen!.Value,ct);return NoContent();}
 [HttpGet("{publicId}/statement"),Authorize(Roles="Customer,Auditor")]
 public async Task<IActionResult> Statement(string publicId,[FromQuery]DateTime? fromDate=null,[FromQuery]DateTime? toDate=null,[FromQuery]int pageNumber=1,[FromQuery]int pageSize=20,CancellationToken ct=default)=>Ok(await tx.StatementAsync(ActorId,publicId,fromDate,toDate,pageNumber,pageSize,ct));
}
