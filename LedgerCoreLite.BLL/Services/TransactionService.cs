using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.BLL.Services;
public sealed class TransactionService(ITransactionRepository transactions)
{
    public Task<TransactionExecutionResult> DepositAsync(int actor,string destination,decimal amount,Guid key,CancellationToken ct)
    { Validation.Account(destination); return Execute(actor,TransactionType.Deposit,null,destination,amount,key,ct); }
    public Task<TransactionExecutionResult> WithdrawAsync(int actor,string source,decimal amount,Guid key,CancellationToken ct)
    { Validation.Account(source); return Execute(actor,TransactionType.Withdrawal,source,null,amount,key,ct); }
    public Task<TransactionExecutionResult> TransferAsync(int actor,string source,string destination,decimal amount,Guid key,CancellationToken ct)
    { Validation.Account(source); Validation.Account(destination); if(source==destination) throw new BusinessException(Failure.Invalid,"Accounts must be different."); return Execute(actor,TransactionType.Transfer,source,destination,amount,key,ct); }
    private Task<TransactionExecutionResult> Execute(int actor,TransactionType type,string? source,string? destination,decimal amount,Guid key,CancellationToken ct)
    { Validation.Id(actor); Validation.Amount(amount); Validation.Key(key); return transactions.ExecuteAsync(actor,type,source,destination,amount,key,ct); }
    public Task<TransactionDetails> GetAsync(int actor,long id,CancellationToken ct)
    { Validation.Id(id); return transactions.GetByIdAsync(actor,id,ct); }
    public Task<IReadOnlyList<AccountStatementEntry>> StatementAsync(int actor,string account,DateTime? from,DateTime? to,int page,int size,CancellationToken ct)
    { Validation.Account(account); Validation.Page(page,size,from,to); return transactions.GetByAccountAsync(actor,account,from,to,page,size,ct); }
    public Task<IReadOnlyList<TransactionAuditData>> AllAsync(int actor,DateTime? from,DateTime? to,int page,int size,CancellationToken ct)
    { Validation.Page(page,size,from,to); return transactions.GetAllAsync(actor,from,to,page,size,ct); }
}
