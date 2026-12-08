using LedgerCoreLite.BLL.Services;
using Xunit;
namespace LedgerCoreLite.UnitTests;
public class PasswordTests
{
 [Fact] public void Hash_and_verify(){var h=new BCryptPasswordHasher();var password="test-password-only";var a=h.Hash(password);var b=h.Hash(password);Assert.NotEqual(password,a);Assert.NotEqual(a,b);Assert.True(h.Verify(password,a));Assert.False(h.Verify("wrong-password",a));}
}
