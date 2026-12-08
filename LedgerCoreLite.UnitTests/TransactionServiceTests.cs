using LedgerCoreLite.BLL;
using LedgerCoreLite.BLL.Services;
using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
using Xunit;
namespace LedgerCoreLite.UnitTests;
public class TransactionServiceTests
{
 [Fact] public async Task Transfer_preserves_key_and_actor()
 {var repo=new Spy();var service=new TransactionService(repo);var key=Guid.NewGuid();await service.TransferAsync(7,"123456","654321",50,key,default);Assert.Equal((7,TransactionType.Transfer,"123456","654321",50m,key),repo.Call!.Value);}
 [Fact] public async Task Same_account_never_calls_repository()
 {var repo=new Spy();var service=new TransactionService(repo);await Assert.ThrowsAsync<BusinessException>(()=>service.TransferAsync(7,"123456","123456",50,Guid.NewGuid(),default));Assert.Null(repo.Call);}
 [Fact] public async Task Invalid_amount_never_calls_repository()
 {var repo=new Spy();var service=new TransactionService(repo);await Assert.ThrowsAsync<BusinessException>(()=>service.DepositAsync(7,"123456",0,Guid.NewGuid(),default));Assert.Null(repo.Call);}
 private sealed class Spy:ITransactionRepository
 {
  public (int,TransactionType,string?,string?,decimal,Guid)? Call;
  public Task<TransactionExecutionResult> ExecuteAsync(int actor,TransactionType type,string? source,string? destination,decimal amount,Guid key,CancellationToken ct=default){Call=(actor,type,source,destination,amount,key);return Task.FromResult(new TransactionExecutionResult(1,false));}
  public Task<TransactionDetails> GetByIdAsync(int a,long t,CancellationToken ct=default)=>throw new NotSupportedException();
  public Task<IReadOnlyList<AccountStatementEntry>> GetByAccountAsync(int a,string p,DateTime? f=null,DateTime? t=null,int n=1,int s=20,CancellationToken ct=default)=>throw new NotSupportedException();
  public Task<IReadOnlyList<TransactionAuditData>> GetAllAsync(int a,DateTime? f=null,DateTime? t=null,int n=1,int s=20,CancellationToken ct=default)=>throw new NotSupportedException();
 }
}
