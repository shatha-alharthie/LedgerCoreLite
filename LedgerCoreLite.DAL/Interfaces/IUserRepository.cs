using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Interfaces;
public interface IUserRepository
{
    Task<int> CreateAsync(string firstName, string phoneNumber, string passwordHash, CancellationToken ct = default);
    Task<UserAuthenticationData?> GetByPhoneAsync(string phoneNumber, CancellationToken ct = default);
    Task<UserData?> GetByIdAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<RoleData>> GetRolesAsync(CancellationToken ct = default);
}