using System.Data;
using LedgerCoreLite.DAL.Infrastructure;
using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.DAL.Repositories;
public sealed class UserRepository(LedgerDb db): IUserRepository
{
    private readonly LedgerDb _db=db;
    public async Task<int> CreateAsync(string firstName, string phoneNumber, string passwordHash, CancellationToken ct = default)
        => (await _db.QueryAsync("dbo.SP_Users_Create", r => r.GetInt32(0), ct, SqlParams.Text("@FirstName", firstName, 100, SqlDbType.NVarChar), SqlParams.Text("@PhoneNumber", phoneNumber, 20), SqlParams.Text("@PasswordHash", passwordHash, 255))).Single();

    public async Task<UserAuthenticationData?> GetByPhoneAsync(string phoneNumber, CancellationToken ct = default)
        => (await _db.QueryAsync("dbo.SP_Users_GetByPhone", r => new UserAuthenticationData(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetBoolean(4),r.GetString(5)), ct, SqlParams.Text("@PhoneNumber", phoneNumber, 20))).SingleOrDefault();

    public async Task<UserData?> GetByIdAsync(int userId, CancellationToken ct = default)
        => (await _db.QueryAsync("dbo.SP_Users_GetById", r => new UserData(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetBoolean(3),r.GetString(4)), ct, SqlParams.Int("@PerformedByUserId", userId))).SingleOrDefault();

    public Task<IReadOnlyList<RoleData>> GetRolesAsync(CancellationToken ct = default)
        => _db.QueryAsync("dbo.SP_Roles_GetAll", r => new RoleData(r.GetByte(0),r.GetString(1)), ct);

}