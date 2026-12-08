using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LedgerCoreLite.DAL.Models;
using Microsoft.IdentityModel.Tokens;
namespace LedgerCoreLite.API.Infrastructure;
public sealed record JwtSettings(string Key,string Issuer,string Audience);
public sealed record LoginResponse(string AccessToken,DateTime ExpiresAtUtc,UserData User);
public sealed class TokenService(JwtSettings settings)
{
 public LoginResponse Issue(UserData user)
 {
  var now=DateTime.UtcNow; var expires=now.AddMinutes(30);
  var claims=new[]{new Claim("sub",user.UserId.ToString(System.Globalization.CultureInfo.InvariantCulture)),new Claim("role",user.RoleName),new Claim("jti",Guid.NewGuid().ToString())};
  var jwt=new JwtSecurityToken(settings.Issuer,settings.Audience,claims,now,expires,new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),SecurityAlgorithms.HmacSha256));
  return new(new JwtSecurityTokenHandler().WriteToken(jwt),expires,user);
 }
}
