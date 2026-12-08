using System.Data;
using Microsoft.Data.SqlClient;
namespace LedgerCoreLite.DAL.Infrastructure;
public sealed class LedgerDb(string connectionString)
{
    private readonly string _connectionString = !string.IsNullOrWhiteSpace(connectionString) ? connectionString : throw new ArgumentException("Missing connection string.");
    private static SqlCommand Command(SqlConnection c, string name, SqlParameter[] parameters)
    {
        var cmd = new SqlCommand(name,c) { CommandType=CommandType.StoredProcedure, CommandTimeout=30 };
        cmd.Parameters.AddRange(parameters); return cmd;
    }
    internal async Task<IReadOnlyList<T>> QueryAsync<T>(string name, Func<SqlDataReader,T> map, CancellationToken ct, params SqlParameter[] parameters)
    {
        await using var c=new SqlConnection(_connectionString); await using var cmd=Command(c,name,parameters);
        await c.OpenAsync(ct); await using var r=await cmd.ExecuteReaderAsync(ct);
        var rows=await Read(r,map,ct); while(await r.NextResultAsync(ct)) { while(await r.ReadAsync(ct)) {} } return rows;
    }
    internal async Task ExecuteAsync(string name,CancellationToken ct,params SqlParameter[] parameters)
    {
        await using var c=new SqlConnection(_connectionString); await using var cmd=Command(c,name,parameters);
        await c.OpenAsync(ct); await cmd.ExecuteNonQueryAsync(ct);
    }
    internal async Task<(IReadOnlyList<T> First,IReadOnlyList<U> Second)> QueryTwoAsync<T,U>(string name,Func<SqlDataReader,T> first,Func<SqlDataReader,U> second,CancellationToken ct,params SqlParameter[] parameters)
    {
        await using var c=new SqlConnection(_connectionString); await using var cmd=Command(c,name,parameters);
        await c.OpenAsync(ct); await using var r=await cmd.ExecuteReaderAsync(ct);
        var a=await Read(r,first,ct); if(!await r.NextResultAsync(ct)) throw new DataException("Missing result set.");
        var b=await Read(r,second,ct); while(await r.NextResultAsync(ct)) { while(await r.ReadAsync(ct)) {} } return (a,b);
    }
    private static async Task<IReadOnlyList<T>> Read<T>(SqlDataReader r,Func<SqlDataReader,T> map,CancellationToken ct)
    { var list=new List<T>(); while(await r.ReadAsync(ct)) list.Add(map(r)); return list; }
    internal static DateTime ReadUtc(SqlDataReader r,int i)=>DateTime.SpecifyKind(r.GetDateTime(i),DateTimeKind.Utc);
}
