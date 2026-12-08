-- Optional demo data; run only after registering the users and provisioning demo roles.
IF DB_NAME() <> 'LedgerCoreLiteDB' THROW 51900,'Select the local LedgerCoreLiteDB database first.',1;
DECLARE @Officer int, @CustomerA int, @CustomerB int;
SELECT @Officer=U.UserId FROM dbo.Users U JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.PhoneNumber='+966500000201' AND R.Name='FinancialOfficer';
SELECT @CustomerA=UserId FROM dbo.Users WHERE PhoneNumber='+966500000203';
SELECT @CustomerB=UserId FROM dbo.Users WHERE PhoneNumber='+966500000204';
IF @Officer IS NULL OR @CustomerA IS NULL OR @CustomerB IS NULL THROW 51901,'Register both demo customers and provision the officer first.',1;
IF NOT EXISTS(SELECT 1 FROM dbo.Accounts WHERE UserId=@CustomerA) EXEC dbo.SP_Accounts_Create @PerformedByUserId=@Officer,@UserId=@CustomerA;
IF NOT EXISTS(SELECT 1 FROM dbo.Accounts WHERE UserId=@CustomerB) EXEC dbo.SP_Accounts_Create @PerformedByUserId=@Officer,@UserId=@CustomerB;
SELECT U.FirstName,A.PublicId,A.Balance,A.IsFrozen FROM dbo.Accounts A JOIN dbo.Users U ON U.UserId=A.UserId WHERE A.UserId IN(@CustomerA,@CustomerB);
-- To demonstrate financial writes, use Swagger deposit/transfer with a fresh UUID.
