using System.Data;
using Microsoft.Data.SqlClient;
namespace LedgerCoreLite.DAL.Infrastructure;
internal static class SqlParams
{
    internal static SqlParameter Int(string n,int v)=>new(n,SqlDbType.Int){Value=v};
    internal static SqlParameter Long(string n,long? v)=>new(n,SqlDbType.BigInt){Value=(object?)v??DBNull.Value};
    internal static SqlParameter Byte(string n,byte v)=>new(n,SqlDbType.TinyInt){Value=v};
    internal static SqlParameter Bit(string n,bool v)=>new(n,SqlDbType.Bit){Value=v};
    internal static SqlParameter Key(string n,Guid v)=>new(n,SqlDbType.UniqueIdentifier){Value=v};
    internal static SqlParameter Text(string n,string? v,int size,SqlDbType type=SqlDbType.VarChar)
    { if(v?.Length>size) throw new ArgumentException("Input exceeds SQL parameter size.",n); return new(n,type,size){Value=(object?)v??DBNull.Value}; }
    internal static SqlParameter Account(string n,string? v)
    { if(v is not null && (v.Length!=6 || v.Any(c=>c<'0'||c>'9'))) throw new ArgumentException("Account must be six digits.",n); return Text(n,v,6,SqlDbType.Char); }
    internal static SqlParameter Money(string n,decimal v)
    { if(v<=0||v>9999999999.99m||v!=decimal.Round(v,2)) throw new ArgumentOutOfRangeException(n); return new(n,SqlDbType.Decimal){Precision=28,Scale=10,Value=v}; }
    internal static SqlParameter Date(string n,DateTime? v)=>new(n,SqlDbType.DateTime2){Scale=3,Value=(object?)v??DBNull.Value};
}
