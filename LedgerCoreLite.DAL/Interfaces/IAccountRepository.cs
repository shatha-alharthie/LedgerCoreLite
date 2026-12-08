using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Interfaces;
public interface IAccountRepository
{
    Task<CreatedAccountData> CreateAsync(int performedByUserId, int userId, CancellationToken ct = default);
    Task<IReadOnlyList<AccountData>> GetByUserIdAsync(int performedByUserId, CancellationToken ct = default);
    Task<AccountData?> GetByPublicIdAsync(int performedByUserId, string publicId, CancellationToken ct = default);
    Task SetFrozenAsync(int performedByUserId, string publicId, bool isFrozen, CancellationToken ct = default);
}