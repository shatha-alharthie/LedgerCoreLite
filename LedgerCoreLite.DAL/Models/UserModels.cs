namespace LedgerCoreLite.DAL.Models;
public sealed record UserData(int UserId,string FirstName,string PhoneNumber,bool IsActive,string RoleName);
public sealed record UserAuthenticationData(int UserId,string FirstName,string PhoneNumber,string PasswordHash,bool IsActive,string RoleName) { public override string ToString()=> $"UserAuthenticationData {{ UserId = {UserId} }}"; }
public sealed record RoleData(byte RoleId,string Name);