namespace LedgerCoreLite.DAL.Models;
public sealed record AccountData(string PublicId,decimal Balance,bool IsFrozen);
public sealed record CreatedAccountData(int AccountId,string PublicId);