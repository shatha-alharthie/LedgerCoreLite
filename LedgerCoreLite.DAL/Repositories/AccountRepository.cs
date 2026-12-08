using System.Data;
using LedgerCoreLite.DAL.Infrastructure;
using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Repositories;
public sealed class AccountRepository(LedgerDb db): IAccountRepository
{
    private readonly LedgerDb _db=db;
    public async Task<CreatedAccountData> CreateAsync(int performedByUserId, int userId, CancellationToken ct = default)
        => (await _db.QueryAsync("dbo.SP_Accounts_Create", r => new CreatedAccountData(r.GetInt32(0),r.GetString(1)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Int("@UserId", userId))).Single();

    public Task<IReadOnlyList<AccountData>> GetByUserIdAsync(int performedByUserId, CancellationToken ct = default)
        => _db.QueryAsync("dbo.SP_Accounts_GetByUserId", r => new AccountData(r.GetString(0), r.GetDecimal(1), r.GetBoolean(2)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId));

    public async Task<AccountData?> GetByPublicIdAsync(int performedByUserId, string publicId, CancellationToken ct = default)
        => (await _db.QueryAsync("dbo.SP_Accounts_GetByPublicId", r => new AccountData(r.GetString(0), r.GetDecimal(1), r.GetBoolean(2)), ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Account("@PublicId", publicId))).SingleOrDefault();

    public Task SetFrozenAsync(int performedByUserId, string publicId, bool isFrozen, CancellationToken ct = default)
        => _db.ExecuteAsync("dbo.SP_Accounts_SetFrozen", ct, SqlParams.Int("@PerformedByUserId", performedByUserId), SqlParams.Account("@PublicId", publicId), SqlParams.Bit("@IsFrozen", isFrozen));

}