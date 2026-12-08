using LedgerCoreLite.API.Contracts;
using LedgerCoreLite.API.Infrastructure;
using LedgerCoreLite.BLL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace LedgerCoreLite.API.Controllers;
[Route("api/auth")]
public sealed class AuthController(AuthService auth,TokenService tokens):ApiControllerBase
{
 [AllowAnonymous,HttpPost("register"),EnableRateLimiting("auth")]
 public async Task<IActionResult> Register(RegisterRequest r,CancellationToken ct)=>StatusCode(201,new{userId=await auth.RegisterAsync(r.FirstName,r.PhoneNumber,r.Password,ct)});
 [AllowAnonymous,HttpPost("login"),EnableRateLimiting("auth")]
 public async Task<IActionResult> Login(LoginRequest r,CancellationToken ct)=>Ok(tokens.Issue(await auth.LoginAsync(r.PhoneNumber,r.Password,ct)));
 [Authorize,HttpGet("me")]
 public async Task<IActionResult> Me(CancellationToken ct)=>Ok(await auth.MeAsync(ActorId,ct));
}
