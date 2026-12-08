CREATE OR ALTER PROCEDURE dbo.SP_Users_Create @FirstName nvarchar(100),@PhoneNumber varchar(20),@PasswordHash varchar(255)
AS
BEGIN
 SET NOCOUNT ON;
 IF NULLIF(TRIM(@FirstName),'') IS NULL OR NULLIF(TRIM(@PhoneNumber),'') IS NULL OR NULLIF(@PasswordHash,'') IS NULL THROW 51301,'Invalid user data.',1;
 INSERT dbo.Users(FirstName,PhoneNumber,PasswordHash,RoleId) SELECT TRIM(@FirstName),@PhoneNumber,@PasswordHash,RoleId FROM dbo.Roles WHERE Name='Customer';
 IF @@ROWCOUNT<>1 THROW 51300,'Customer role is missing.',1;
 SELECT CONVERT(int,SCOPE_IDENTITY()) UserId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Users_GetByPhone @PhoneNumber varchar(20)
AS
BEGIN
 SET NOCOUNT ON;
 SELECT U.UserId,U.FirstName,U.PhoneNumber,U.PasswordHash,U.IsActive,R.Name RoleName FROM dbo.Users U JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.PhoneNumber=@PhoneNumber;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Users_GetById @PerformedByUserId int
AS
BEGIN
 SET NOCOUNT ON;
 SELECT U.UserId,U.FirstName,U.PhoneNumber,U.IsActive,R.Name RoleName FROM dbo.Users U JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Roles_GetAll 
AS
BEGIN
 SET NOCOUNT ON;
 SELECT RoleId,Name FROM dbo.Roles ORDER BY RoleId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Accounts_Create @PerformedByUserId int,@UserId int
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @PublicId char(6),@AccountId int,@Attempt int=0;
 WHILE @Attempt<3
 BEGIN
  SET @Attempt+=1;
  SET @PublicId=RIGHT('000000'+CONVERT(varchar(6),ABS(CONVERT(bigint,CHECKSUM(NEWID())))%1000000),6);
  BEGIN TRY
   BEGIN TRAN;
   IF NOT EXISTS(SELECT 1 FROM dbo.Users U WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1 AND R.Name='FinancialOfficer') THROW 51010,'Unauthorized operation.',1;
   IF NOT EXISTS(SELECT 1 FROM dbo.Users U WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.UserId=@UserId AND U.IsActive=1 AND R.Name='Customer') THROW 51011,'Invalid customer.',1;
   INSERT dbo.Accounts(PublicId,UserId,AccountType) VALUES(@PublicId,@UserId,1);
   SET @AccountId=CONVERT(int,SCOPE_IDENTITY());
   INSERT dbo.AuditLogs(PerformedByUserId,TableName,RecordId,ActionType) VALUES(@PerformedByUserId,'Accounts',@AccountId,'CreateAccount');
   COMMIT; SELECT @AccountId AccountId,@PublicId PublicId; RETURN;
  END TRY BEGIN CATCH
   IF XACT_STATE()<>0 ROLLBACK;
   IF ERROR_NUMBER() NOT IN(2601,2627) THROW;
  END CATCH;
 END;
 THROW 51012,'Unable to generate a unique account number.',1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Accounts_GetByUserId @PerformedByUserId int
AS
BEGIN
 SET NOCOUNT ON;
DECLARE @RoleName varchar(30); SELECT @RoleName=R.Name FROM dbo.Users U JOIN dbo.Roles R ON R.RoleId=U.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @RoleName IS NULL OR @RoleName<>'Customer' THROW 51013,'Unauthorized operation.',1; SELECT PublicId,Balance,IsFrozen FROM dbo.Accounts WHERE UserId=@PerformedByUserId AND AccountType=1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Accounts_GetByPublicId @PerformedByUserId int,@PublicId char(6)
AS
BEGIN
 SET NOCOUNT ON;
DECLARE @RoleName varchar(30); SELECT @RoleName=R.Name FROM dbo.Users U JOIN dbo.Roles R ON R.RoleId=U.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @RoleName IS NULL OR @RoleName NOT IN('Customer','FinancialOfficer') THROW 51401,'Access denied.',1; SELECT PublicId,Balance,IsFrozen FROM dbo.Accounts WHERE PublicId=@PublicId AND AccountType=1 AND (@RoleName='FinancialOfficer' OR UserId=@PerformedByUserId);
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Accounts_SetFrozen @PerformedByUserId int,@PublicId char(6),@IsFrozen bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @AccountId int,@Old bit;
 BEGIN TRY BEGIN TRAN;
 IF NOT EXISTS(SELECT 1 FROM dbo.Users U WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1 AND R.Name='FinancialOfficer') THROW 51014,'Unauthorized operation.',1;
 IF @IsFrozen IS NULL THROW 51015,'Invalid account state.',1;
 SELECT @AccountId=AccountId,@Old=IsFrozen FROM dbo.Accounts WITH(UPDLOCK,HOLDLOCK) WHERE PublicId=@PublicId AND AccountType=1;
 IF @AccountId IS NULL THROW 51016,'Account not found.',1;
 IF @Old<>@IsFrozen BEGIN UPDATE dbo.Accounts SET IsFrozen=@IsFrozen WHERE AccountId=@AccountId;
 INSERT dbo.AuditLogs(PerformedByUserId,TableName,RecordId,ActionType) VALUES(@PerformedByUserId,'Accounts',@AccountId,CASE WHEN @IsFrozen=1 THEN 'FreezeAccount' ELSE 'UnfreezeAccount' END); END;
 COMMIT; END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Transactions_Execute @PerformedByUserId int,@TransactionType tinyint,@SourcePublicId char(6)=NULL,@DestinationPublicId char(6)=NULL,@Amount decimal(28,10),@IdempotencyKey uniqueidentifier
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @RoleName varchar(30),@S int,@D int,@Cash int,@Owner int,@SB decimal(12,2),@DB decimal(12,2),@SF bit,@DF bit,@SD decimal(12,2),@DD decimal(12,2),@Id bigint,@EU int,@ET tinyint,@EA decimal(12,2),@LockResult int,@Resource nvarchar(255),@First int,@Second int,@Dummy int;
 BEGIN TRY
 IF @Amount IS NULL OR @Amount<=0 OR @Amount<>ROUND(@Amount,2) OR @Amount>9999999999.99 THROW 51100,'Invalid amount.',1;
 IF @IdempotencyKey IS NULL THROW 51101,'Idempotency key is required.',1;
 IF @TransactionType IS NULL OR @TransactionType NOT IN(1,2,3) THROW 51102,'Invalid transaction type.',1;
 IF (@TransactionType=1 AND (@SourcePublicId IS NOT NULL OR @DestinationPublicId IS NULL)) OR (@TransactionType=2 AND (@SourcePublicId IS NULL OR @DestinationPublicId IS NOT NULL)) OR (@TransactionType=3 AND (@SourcePublicId IS NULL OR @DestinationPublicId IS NULL)) THROW 51103,'Invalid account parameters.',1;
 BEGIN TRAN;
 SET @Resource=N'LedgerCore:Transaction:'+CONVERT(nvarchar(36),@IdempotencyKey);
 EXEC @LockResult=sys.sp_getapplock @Resource=@Resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
 IF @LockResult<0 THROW 51104,'Unable to acquire request lock.',1;
 SELECT @RoleName=R.Name FROM dbo.Users U WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @RoleName IS NULL THROW 51105,'Invalid or inactive user.',1;
 IF @TransactionType IN(1,2) AND @RoleName<>'FinancialOfficer' THROW 51106,'Unauthorized financial operation.',1;
 IF @TransactionType=3 AND @RoleName<>'Customer' THROW 51107,'Unauthorized transfer.',1;
 SELECT @Cash=AccountId FROM dbo.Accounts WHERE AccountType=2;
 IF @TransactionType IN(1,2) AND @Cash IS NULL THROW 51108,'Internal account is missing.',1;
 IF @TransactionType=1 SET @S=@Cash; ELSE SELECT @S=AccountId FROM dbo.Accounts WHERE PublicId=@SourcePublicId AND AccountType=1;
 IF @TransactionType=2 SET @D=@Cash; ELSE SELECT @D=AccountId FROM dbo.Accounts WHERE PublicId=@DestinationPublicId AND AccountType=1;
 IF @S IS NULL OR @D IS NULL THROW 51109,'Account not found.',1;
 IF @S=@D THROW 51110,'Accounts must be different.',1;
 SELECT @Id=TransactionId,@EU=PerformedByUserId,@ET=TransactionType,@EA=Amount FROM dbo.Transactions WHERE IdempotencyKey=@IdempotencyKey;
 IF @Id IS NOT NULL BEGIN
  IF @EU<>@PerformedByUserId OR @ET<>@TransactionType OR @EA<>@Amount OR NOT EXISTS(SELECT 1 FROM dbo.TransactionEntries WHERE TransactionId=@Id AND AccountId=@S AND Amount=@Amount) OR NOT EXISTS(SELECT 1 FROM dbo.TransactionEntries WHERE TransactionId=@Id AND AccountId=@D AND Amount=-@Amount) OR (SELECT COUNT(*) FROM dbo.TransactionEntries WHERE TransactionId=@Id)<>2 THROW 51111,'Idempotency key conflicts with an existing request.',1;
  COMMIT; SELECT @Id TransactionId,CAST(1 AS bit) IsReplay; RETURN;
 END;
 SET @First=CASE WHEN @S<@D THEN @S ELSE @D END; SET @Second=CASE WHEN @S<@D THEN @D ELSE @S END;
 SELECT @Dummy=AccountId FROM dbo.Accounts WITH(UPDLOCK,HOLDLOCK) WHERE AccountId=@First;
 SELECT @Dummy=AccountId FROM dbo.Accounts WITH(UPDLOCK,HOLDLOCK) WHERE AccountId=@Second;
 SELECT @SB=Balance,@SF=IsFrozen,@Owner=UserId FROM dbo.Accounts WHERE AccountId=@S;
 SELECT @DB=Balance,@DF=IsFrozen FROM dbo.Accounts WHERE AccountId=@D;
 IF @SB IS NULL OR @DB IS NULL THROW 51112,'Account not found.',1;
 IF @SF=1 OR @DF=1 THROW 51113,'Account is frozen.',1;
 IF @TransactionType=3 AND (@Owner IS NULL OR @Owner<>@PerformedByUserId) THROW 51114,'Account ownership validation failed.',1;
 SET @SD=CASE WHEN @TransactionType=1 THEN @Amount ELSE -@Amount END;
 SET @DD=CASE WHEN @TransactionType=2 THEN -@Amount ELSE @Amount END;
 IF @SB+@SD<0 OR @DB+@DD<0 THROW 51115,'Insufficient balance.',1;
 INSERT dbo.Transactions(PerformedByUserId,TransactionType,Amount,IdempotencyKey) VALUES(@PerformedByUserId,@TransactionType,@Amount,@IdempotencyKey);
 SET @Id=CONVERT(bigint,SCOPE_IDENTITY());
 UPDATE dbo.Accounts SET Balance=Balance+@SD WHERE AccountId=@S;
 UPDATE dbo.Accounts SET Balance=Balance+@DD WHERE AccountId=@D;
 INSERT dbo.TransactionEntries(TransactionId,AccountId,Amount) VALUES(@Id,@S,@Amount),(@Id,@D,-@Amount);
 IF (SELECT COUNT(*) FROM dbo.TransactionEntries WHERE TransactionId=@Id)<>2 OR (SELECT SUM(Amount) FROM dbo.TransactionEntries WHERE TransactionId=@Id)<>0 THROW 51116,'Ledger entries are not balanced.',1;
 INSERT dbo.AuditLogs(PerformedByUserId,TableName,RecordId,ActionType) VALUES(@PerformedByUserId,'Transactions',@Id,CASE @TransactionType WHEN 1 THEN 'Deposit' WHEN 2 THEN 'Withdrawal' WHEN 3 THEN 'Transfer' END);
 COMMIT; SELECT @Id TransactionId,CAST(0 AS bit) IsReplay;
 END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Transactions_GetById @PerformedByUserId int,@TransactionId bigint
AS
BEGIN
 SET NOCOUNT ON;
DECLARE @RoleName varchar(30); SELECT @RoleName=R.Name FROM dbo.Users U JOIN dbo.Roles R ON R.RoleId=U.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @RoleName IS NULL THROW 51500,'Unauthorized operation.',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Transactions T WHERE T.TransactionId=@TransactionId AND (@RoleName='Auditor' OR (@RoleName='FinancialOfficer' AND T.PerformedByUserId=@PerformedByUserId) OR (@RoleName='Customer' AND EXISTS(SELECT 1 FROM dbo.TransactionEntries E JOIN dbo.Accounts A ON A.AccountId=E.AccountId WHERE E.TransactionId=T.TransactionId AND A.UserId=@PerformedByUserId)))) THROW 51501,'Transaction not found or access denied.',1;
 SELECT TransactionId,TransactionType,Amount,CreatedAt FROM dbo.Transactions WHERE TransactionId=@TransactionId;
 SELECT A.PublicId,E.Amount LedgerAmount,CASE WHEN A.AccountType=1 THEN -E.Amount ELSE E.Amount END BalanceChange,E.CreatedAt FROM dbo.TransactionEntries E JOIN dbo.Accounts A ON A.AccountId=E.AccountId WHERE E.TransactionId=@TransactionId AND (@RoleName='Auditor' OR (@RoleName='FinancialOfficer' AND A.AccountType=1) OR (@RoleName='Customer' AND A.UserId=@PerformedByUserId));
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Transactions_GetByAccount @PerformedByUserId int,@PublicId char(6),@FromDate datetime2(3)=NULL,@ToDate datetime2(3)=NULL,@PageNumber int=1,@PageSize int=20
AS
BEGIN
 SET NOCOUNT ON;
DECLARE @RoleName varchar(30); SELECT @RoleName=R.Name FROM dbo.Users U JOIN dbo.Roles R ON R.RoleId=U.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @PageNumber IS NULL OR @PageSize IS NULL OR @PageNumber<1 OR @PageSize NOT BETWEEN 1 AND 100 THROW 51510,'Invalid pagination.',1; IF @FromDate IS NOT NULL AND @ToDate IS NOT NULL AND @FromDate>=@ToDate THROW 51511,'Invalid date range.',1;
 DECLARE @AccountId int;
 SELECT @AccountId=AccountId FROM dbo.Accounts WHERE PublicId=@PublicId AND (@RoleName='Auditor' OR (@RoleName='Customer' AND UserId=@PerformedByUserId AND AccountType=1));
 IF @AccountId IS NULL THROW 51513,'Account not found or access denied.',1;
 SELECT T.TransactionId,T.TransactionType,T.Amount TransactionAmount,E.Amount LedgerAmount,CASE WHEN A.AccountType=1 THEN -E.Amount ELSE E.Amount END BalanceChange,E.CreatedAt FROM dbo.TransactionEntries E JOIN dbo.Transactions T ON T.TransactionId=E.TransactionId JOIN dbo.Accounts A ON A.AccountId=E.AccountId WHERE E.AccountId=@AccountId AND (@FromDate IS NULL OR E.CreatedAt>=@FromDate) AND (@ToDate IS NULL OR E.CreatedAt<@ToDate) ORDER BY E.CreatedAt DESC,E.EntryId DESC OFFSET (CONVERT(bigint,@PageNumber)-1)*@PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Transactions_GetAll @PerformedByUserId int,@FromDate datetime2(3)=NULL,@ToDate datetime2(3)=NULL,@PageNumber int=1,@PageSize int=20
AS
BEGIN
 SET NOCOUNT ON;
DECLARE @RoleName varchar(30); SELECT @RoleName=R.Name FROM dbo.Users U JOIN dbo.Roles R ON R.RoleId=U.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @RoleName IS NULL OR @RoleName<>'Auditor' THROW 51520,'Access denied.',1; IF @PageNumber IS NULL OR @PageSize IS NULL OR @PageNumber<1 OR @PageSize NOT BETWEEN 1 AND 100 THROW 51510,'Invalid pagination.',1; IF @FromDate IS NOT NULL AND @ToDate IS NOT NULL AND @FromDate>=@ToDate THROW 51511,'Invalid date range.',1;
 SELECT TransactionId,TransactionType,Amount,PerformedByUserId,CreatedAt FROM dbo.Transactions WHERE (@FromDate IS NULL OR CreatedAt>=@FromDate) AND (@ToDate IS NULL OR CreatedAt<@ToDate) ORDER BY CreatedAt DESC,TransactionId DESC OFFSET (CONVERT(bigint,@PageNumber)-1)*@PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Ledger_GetByTransaction @PerformedByUserId int,@TransactionId bigint
AS
BEGIN
 SET NOCOUNT ON;
DECLARE @RoleName varchar(30); SELECT @RoleName=R.Name FROM dbo.Users U JOIN dbo.Roles R ON R.RoleId=U.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @RoleName IS NULL OR @RoleName<>'Auditor' THROW 51600,'Access denied.',1; SELECT E.EntryId,E.TransactionId,A.PublicId,A.AccountType,ABS(E.Amount) Amount,CASE WHEN E.Amount>0 THEN 'Debit' ELSE 'Credit' END EntryType,E.CreatedAt FROM dbo.TransactionEntries E JOIN dbo.Accounts A ON A.AccountId=E.AccountId WHERE E.TransactionId=@TransactionId ORDER BY E.EntryId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_Reconciliation_GetReport @PerformedByUserId int
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON; SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
 BEGIN TRY BEGIN TRAN;
 IF NOT EXISTS(SELECT 1 FROM dbo.Users U JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1 AND R.Name='Auditor') THROW 51200,'Unauthorized operation.',1;
 ;WITH B AS(SELECT A.AccountId,A.PublicId,A.AccountType,A.Balance StoredBalance,CONVERT(decimal(28,2),CASE WHEN A.AccountType=1 THEN -COALESCE(SUM(E.Amount),0) ELSE COALESCE(SUM(E.Amount),0) END) CalculatedBalance FROM dbo.Accounts A LEFT JOIN dbo.TransactionEntries E ON A.AccountId=E.AccountId GROUP BY A.AccountId,A.PublicId,A.AccountType,A.Balance)
 SELECT AccountId,PublicId,AccountType,StoredBalance,CalculatedBalance,StoredBalance-CalculatedBalance Difference,CAST(CASE WHEN StoredBalance=CalculatedBalance THEN 1 ELSE 0 END AS bit) IsBalanced FROM B;
 SELECT T.TransactionId,COUNT(E.EntryId) EntryCount,COALESCE(SUM(E.Amount),0) LedgerTotal FROM dbo.Transactions T LEFT JOIN dbo.TransactionEntries E ON T.TransactionId=E.TransactionId GROUP BY T.TransactionId HAVING COUNT(E.EntryId)<>2 OR COALESCE(SUM(E.Amount),0)<>0;
 COMMIT; END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SP_AuditLogs_GetAll @PerformedByUserId int,@TableName varchar(128)=NULL,@RecordId bigint=NULL,@PageNumber int=1,@PageSize int=20
AS
BEGIN
 SET NOCOUNT ON;
DECLARE @RoleName varchar(30); SELECT @RoleName=R.Name FROM dbo.Users U JOIN dbo.Roles R ON R.RoleId=U.RoleId WHERE U.UserId=@PerformedByUserId AND U.IsActive=1;
 IF @RoleName IS NULL OR @RoleName<>'Auditor' THROW 51700,'Access denied.',1; IF @PageNumber IS NULL OR @PageSize IS NULL OR @PageNumber<1 OR @PageSize NOT BETWEEN 1 AND 100 THROW 51701,'Invalid pagination.',1; SELECT L.AuditLogId,L.PerformedByUserId,U.FirstName PerformedBy,L.TableName,L.RecordId,L.ActionType,L.CreatedAt FROM dbo.AuditLogs L JOIN dbo.Users U ON U.UserId=L.PerformedByUserId WHERE (@TableName IS NULL OR L.TableName=@TableName) AND (@RecordId IS NULL OR L.RecordId=@RecordId) ORDER BY L.CreatedAt DESC,L.AuditLogId DESC OFFSET (CONVERT(bigint,@PageNumber)-1)*@PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
END;
GO
