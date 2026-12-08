using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.BLL.Services;
public sealed class AccountService(IAccountRepository accounts)
{
    public Task<CreatedAccountData> CreateAsync(int actor,int customer,CancellationToken ct)
    { Validation.Id(customer); return accounts.CreateAsync(actor,customer,ct); }
    public Task<IReadOnlyList<AccountData>> MineAsync(int actor,CancellationToken ct)=>accounts.GetByUserIdAsync(actor,ct);
    public async Task<AccountData> GetAsync(int actor,string number,CancellationToken ct)
    { Validation.Account(number); return await accounts.GetByPublicIdAsync(actor,number,ct)??throw new BusinessException(Failure.NotFound,"Account not found."); }
    public Task FreezeAsync(int actor,string number,bool frozen,CancellationToken ct)
    { Validation.Account(number); return accounts.SetFrozenAsync(actor,number,frozen,ct); }
}
