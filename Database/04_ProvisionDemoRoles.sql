-- LOCAL DEVELOPMENT ONLY. First register two distinct users via POST /api/auth/register
-- using the two E.164 numbers below and a password you select locally.
-- Execute as the database owner in LedgerCoreLiteDB, not as the application role.
IF DB_NAME() <> 'LedgerCoreLiteDB' THROW 51900,'Select the local LedgerCoreLiteDB database first.',1;
IF (SELECT COUNT(*) FROM dbo.Users WHERE PhoneNumber IN ('+966500000201','+966500000202'))<>2 THROW 51901,'Register both demo users first.',1;
UPDATE U SET RoleId=R.RoleId FROM dbo.Users U CROSS JOIN dbo.Roles R WHERE U.PhoneNumber='+966500000201' AND R.Name='FinancialOfficer';
UPDATE U SET RoleId=R.RoleId FROM dbo.Users U CROSS JOIN dbo.Roles R WHERE U.PhoneNumber='+966500000202' AND R.Name='Auditor';
SELECT U.UserId,U.PhoneNumber,R.Name FROM dbo.Users U JOIN dbo.Roles R ON U.RoleId=R.RoleId WHERE U.PhoneNumber IN ('+966500000201','+966500000202');
