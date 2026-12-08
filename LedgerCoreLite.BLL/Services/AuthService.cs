using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Models;
namespace LedgerCoreLite.BLL.Services;
public interface IPasswordHasher { string Hash(string password); bool Verify(string password,string hash); }
public sealed class BCryptPasswordHasher:IPasswordHasher
{
    public string Hash(string password)=>BCrypt.Net.BCrypt.HashPassword(password,12);
    public bool Verify(string password,string hash)
    { try { return BCrypt.Net.BCrypt.Verify(password,hash); } catch (BCrypt.Net.SaltParseException) { return false; } catch(ArgumentException) { return false; } }
}
public sealed class AuthService(IUserRepository users,IPasswordHasher hasher)
{
    private static readonly string DummyHash=BCrypt.Net.BCrypt.HashPassword("dummy-not-an-account",12);
    public Task<int> RegisterAsync(string name,string phone,string password,CancellationToken ct)
    { name=Validation.Name(name); phone=Validation.Phone(phone); Validation.Password(password); return users.CreateAsync(name,phone,hasher.Hash(password),ct); }
    public async Task<UserData> LoginAsync(string phone,string password,CancellationToken ct)
    {
        phone=Validation.Phone(phone); Validation.Password(password);
        var user=await users.GetByPhoneAsync(phone,ct);
        var valid=hasher.Verify(password,user?.PasswordHash??DummyHash);
        if(user is null || !user.IsActive || !valid) throw new BusinessException(Failure.Unauthenticated,"Invalid credentials.");
        return new(user.UserId,user.FirstName,user.PhoneNumber,user.IsActive,user.RoleName);
    }
    public async Task<UserData> MeAsync(int actor,CancellationToken ct)=>await users.GetByIdAsync(actor,ct)??throw new BusinessException(Failure.Unauthenticated,"Account is unavailable.");
}
