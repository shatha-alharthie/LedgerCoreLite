using LedgerCoreLite.BLL;
using Xunit;
namespace LedgerCoreLite.UnitTests;
public class ValidationTests
{
 [Theory][InlineData("0500000101")][InlineData("+966500000101")][InlineData("00966500000101")]
 public void Phone_is_normalized(string value)=>Assert.Equal("+966500000101",Validation.Phone(value));
 [Theory][InlineData("123")][InlineData("050000010x")][InlineData("+15551234567")]
 public void Invalid_phone_rejected(string value)=>Assert.Throws<BusinessException>(()=>Validation.Phone(value));
 [Theory][InlineData("000001")][InlineData("245641")]
 public void Account_accepted(string value)=>Validation.Account(value);
 [Theory][InlineData("12345")][InlineData("1234567")][InlineData("12345x")]
 public void Account_rejected(string value)=>Assert.Throws<BusinessException>(()=>Validation.Account(value));
 [Fact] public void Money_validation(){Validation.Amount(0.01m);Validation.Amount(1000.25m);Assert.Throws<BusinessException>(()=>Validation.Amount(0));Assert.Throws<BusinessException>(()=>Validation.Amount(-1));Assert.Throws<BusinessException>(()=>Validation.Amount(1.001m));Assert.Throws<BusinessException>(()=>Validation.Amount(10000000000m));}
 [Fact] public void Empty_key_rejected()=>Assert.Throws<BusinessException>(()=>Validation.Key(Guid.Empty));
 [Fact] public void Bad_page_rejected()=>Assert.Throws<BusinessException>(()=>Validation.Page(0,101));
 [Fact] public void Reversed_date_range_rejected(){var utc=DateTime.UtcNow;Assert.Throws<BusinessException>(()=>Validation.Page(1,20,utc,utc.AddDays(-1)));}
}
