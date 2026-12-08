using System.ComponentModel.DataAnnotations;
namespace LedgerCoreLite.API.Contracts;
public sealed record RegisterRequest([Required]string FirstName,[Required]string PhoneNumber,[Required]string Password);
public sealed record LoginRequest([Required]string PhoneNumber,[Required]string Password);
public sealed record CreateAccountRequest(int CustomerUserId);
public sealed record FreezeRequest([Required]bool? IsFrozen);
public sealed record CashRequest([Required]string PublicId,decimal Amount);
public sealed record TransferRequest([Required]string SourcePublicId,[Required]string DestinationPublicId,decimal Amount);
