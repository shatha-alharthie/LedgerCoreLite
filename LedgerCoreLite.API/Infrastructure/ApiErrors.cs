using LedgerCoreLite.BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace LedgerCoreLite.API.Infrastructure;
public sealed class ApiErrors(RequestDelegate next,ILogger<ApiErrors> logger)
{
 public async Task InvokeAsync(HttpContext context)
 {
  try { await next(context); }
  catch(OperationCanceledException) when(context.RequestAborted.IsCancellationRequested){return;}
  catch(Exception ex) when(!context.Response.HasStarted)
  {
            
            var (status,title)=ex switch
   {
    BusinessException b=>(b.Failure switch {Failure.Invalid=>400,Failure.Unauthenticated=>401,Failure.Forbidden=>403,Failure.NotFound=>404,Failure.Conflict=>409,_=>500},b.Message),
    SqlException s=>Map(s.Number),
    _=>(500,"An unexpected error occurred.")
   };
   // Do not log SQL text, tokens, request bodies, hashes or personal details.
   if(status>=500) logger.LogError("Request failed. Trace={Trace}, Type={Type}, SqlCode={SqlCode}",context.TraceIdentifier,ex.GetType().Name,(ex as SqlException)?.Number);
   else logger.LogWarning("Request rejected. Trace={Trace}, Status={Status}, SqlCode={SqlCode}",context.TraceIdentifier,status,(ex as SqlException)?.Number);
   context.Response.StatusCode=status;
   await context.Response.WriteAsJsonAsync(new ProblemDetails{Status=status,Title=title,Extensions={ ["traceId"]=context.TraceIdentifier }},options:null,contentType:"application/problem+json",cancellationToken:context.RequestAborted);
  }
 }
 private static (int,string) Map(int code)=>code switch
 {
  2601 or 2627=>(409,"A unique value already exists."),
  51010 or 51013 or 51014 or 51105 or 51106 or 51107 or 51114 or 51200 or 51400 or 51401 or 51500 or 51512 or 51520 or 51600 or 51700=>(403,"Access denied."),
  51011 or 51016 or 51109 or 51112 or 51501 or 51513=>(404,"Resource not found or unavailable."),
  51111=>(409,"Idempotency key conflicts with a previous request."),
  51113=>(409,"Account is frozen."),51115=>(409,"Insufficient balance."),
  8115=>(409,"The operation exceeds a supported numeric limit."),
  51104 or 1205 or -2=>(503,"Database is busy; retry using the same idempotency key."),
  51015 or 51100 or 51101 or 51102 or 51103 or 51110 or 51301 or 51302 or 51303 or 51510 or 51511 or 51521 or 51522 or 51701=>(400,"Invalid request."),
  _=>(500,"Database operation failed.")
 };
}
