namespace LedgerCoreLite.BLL;
public enum Failure { Invalid, Unauthenticated, Forbidden, NotFound, Conflict }
public sealed class BusinessException(Failure failure,string message):Exception(message)
{ public Failure Failure {get;}=failure; }
