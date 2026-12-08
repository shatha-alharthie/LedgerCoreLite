using System.Security.Claims;
using LedgerCoreLite.BLL;
using Microsoft.AspNetCore.Mvc;
namespace LedgerCoreLite.API.Controllers;
[ApiController]
public abstract class ApiControllerBase:ControllerBase
{
 protected int ActorId=>int.TryParse(User.FindFirstValue("sub"),out var id)&&id>0?id:throw new BusinessException(Failure.Unauthenticated,"Invalid identity.");
 protected static Guid RequestKey(string? value)=>Guid.TryParse(value,out var key)&&key!=Guid.Empty?key:throw new BusinessException(Failure.Invalid,"A valid Idempotency-Key header is required.");
}
