using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using LedgerCoreLite.DAL.Infrastructure;
using LedgerCoreLite.DAL.Repositories;
using Xunit;
namespace LedgerCoreLite.IntegrationTests;
public sealed class SqlFixture:IAsyncLifetime
{
 private readonly string _name="LedgerCoreTest_"+Guid.NewGuid().ToString("N");
 private string? _master; private string? _test; private bool _created;
 public UserRepository Users {get;private set;}=null!;
 public AccountRepository Accounts {get;private set;}=null!;
 public TransactionRepository Transactions {get;private set;}=null!;
 public AuditRepository Audit {get;private set;}=null!;
 public int Officer {get;private set;} public int Auditor {get;private set;}
 public string Connection=>_test??throw new InvalidOperationException("Fixture not initialized.");
 public async Task InitializeAsync()
 {
  var raw=Environment.GetEnvironmentVariable("LEDGERCORE_TEST_SQL")??throw new InvalidOperationException("Set LEDGERCORE_TEST_SQL to a LOCAL SQL Server connection with create database permission.");
  var builder=new SqlConnectionStringBuilder(raw){InitialCatalog="master"}; _master=builder.ConnectionString;
  builder.InitialCatalog=_name; _test=builder.ConnectionString;
  await Run(_master,$"CREATE DATABASE [{_name}]"); _created=true;
  try{
   foreach(var name in new[]{"01_Schema.sql","02_Procedures.sql","03_Permissions.sql"})
    foreach(var batch in Regex.Split(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,"Database",name)),@"(?im)^\s*GO\s*$"))
     if(!string.IsNullOrWhiteSpace(batch)) await Run(Connection,batch);
   var db=new LedgerDb(Connection); Users=new(db); Accounts=new(db); Transactions=new(db); Audit=new(db);
   Officer=await CreateUser("Officer","+966500000001","FinancialOfficer"); Auditor=await CreateUser("Auditor","+966500000002","Auditor");
  }catch{await DisposeAsync();throw;}
 }
 private static async Task Run(string cs,string sql){await using var c=new SqlConnection(cs);await c.OpenAsync();await using var cmd=new SqlCommand(sql,c){CommandTimeout=60};await cmd.ExecuteNonQueryAsync();}
 public Task Execute(string sql)=>Run(Connection,sql);
 public async Task<T> Scalar<T>(string sql,params SqlParameter[] args){await using var c=new SqlConnection(Connection);await c.OpenAsync();await using var cmd=new SqlCommand(sql,c);cmd.Parameters.AddRange(args);return (T)(await cmd.ExecuteScalarAsync()??throw new InvalidOperationException("No scalar value."));}
 private async Task<int> CreateUser(string name,string phone,string role)
 {
  await using var c=new SqlConnection(Connection);await c.OpenAsync();
  await using var cmd=new SqlCommand("INSERT dbo.Users(FirstName,PhoneNumber,PasswordHash,RoleId) SELECT @name,@phone,'TEST_ONLY',RoleId FROM dbo.Roles WHERE Name=@role; SELECT CONVERT(int,SCOPE_IDENTITY());",c);
  cmd.Parameters.Add("@name",System.Data.SqlDbType.NVarChar,100).Value=name;cmd.Parameters.Add("@phone",System.Data.SqlDbType.VarChar,20).Value=phone;cmd.Parameters.Add("@role",System.Data.SqlDbType.VarChar,30).Value=role;
  return (int)(await cmd.ExecuteScalarAsync())!;
 }
 private int _next=10;
 public async Task<(int A,string Source,int B,string Destination)> Pair(decimal a=0,decimal b=0)
 {
  var u=await CreateUser("Source","+9665"+Interlocked.Increment(ref _next).ToString("D8"),"Customer");
  var v=await CreateUser("Destination","+9665"+Interlocked.Increment(ref _next).ToString("D8"),"Customer");
  var s=(await Accounts.CreateAsync(Officer,u)).PublicId;var d=(await Accounts.CreateAsync(Officer,v)).PublicId;
  if(a>0)await Transactions.ExecuteAsync(Officer,LedgerCoreLite.DAL.Models.TransactionType.Deposit,null,s,a,Guid.NewGuid());
  if(b>0)await Transactions.ExecuteAsync(Officer,LedgerCoreLite.DAL.Models.TransactionType.Deposit,null,d,b,Guid.NewGuid());
  return (u,s,v,d);
 }
 public async Task DisposeAsync()
 {
  if(!_created || _master is null)return;
  SqlConnection.ClearAllPools();
  await Run(_master,$"ALTER DATABASE [{_name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_name}];");_created=false;
 }
}
