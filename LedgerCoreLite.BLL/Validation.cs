using System.Text.RegularExpressions;
namespace LedgerCoreLite.BLL;
public static class Validation
{
    public static string Phone(string? value)
    {
        var p=(value??"").Trim();
        if (Regex.IsMatch(p,@"^05[0-9]{8}$")) p="+966"+p[1..];
        if (Regex.IsMatch(p,@"^009665[0-9]{8}$")) p="+"+p[2..];
        if (!Regex.IsMatch(p,@"^\+9665[0-9]{8}$")) throw Invalid("Use a valid Saudi mobile number.");
        return p;
    }
    public static string Name(string? value)
    { var n=(value??"").Trim(); if(n.Length is <1 or >100) throw Invalid("Name must contain 1–100 characters."); return n; }
    public static void Password(string? value)
    { if(value is null || value.Length<8 || System.Text.Encoding.UTF8.GetByteCount(value)>72 || value.Contains('\0')) throw Invalid("Password must be at least 8 characters and at most 72 UTF-8 bytes, without NUL."); }
    public static void Account(string? value)
    { if(value is null || value.Length!=6 || value.Any(c=>c<'0'||c>'9')) throw Invalid("Account number must contain six digits."); }
    public static void Amount(decimal value)
    { if(value<=0 || value>9999999999.99m || value!=decimal.Round(value,2)) throw Invalid("Amount must be positive with at most two decimal places."); }
    public static void Key(Guid value) { if(value==Guid.Empty) throw Invalid("Idempotency-Key must be a non-empty UUID."); }
    public static void Id(long value) { if(value<=0) throw Invalid("Invalid identifier."); }
    public static void Page(int number,int size,DateTime? from=null,DateTime? to=null)
    { if(number<1 || size is <1 or >100 || (from.HasValue && to.HasValue && from>=to)) throw Invalid("Invalid pagination or date range.");
      if ((from.HasValue && from.Value.Kind!=DateTimeKind.Utc)||(to.HasValue && to.Value.Kind!=DateTimeKind.Utc)) throw Invalid("Dates must be UTC (Z suffix)."); }
    private static BusinessException Invalid(string message)=>new(Failure.Invalid,message);
}
