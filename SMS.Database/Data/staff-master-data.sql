/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
INSERT INTO staffmaster
(FNAME,DESIGNATION,EMPCODE,MOBILE,PASSWORD,PASSWORDSALT,ROLEID,ISACTIVE,CREATEDON,LASTUPDATEDON,CREATEDBY,LASTUPDATEDBY)
VALUES
('Scan Id','ASS. TEACHER','101','admin','u+UCimi3cVZbIL6aczviFk62ZrBzFkaHmRos7KY5ir9GGm+rzIEScBpBPd7L2WXEAD8tadNi3dPmy4sTAyA0ONrWKoEjlQ==',
'9y+AF9FTBkaQgKSaL293zZzIsUUuSarJB4v/YnVaNA9Z9m5jKWHhNlhcCu9JLVAc8AMtGbIw8k5xrdsG6F9ckaZRpdhimw==',1,1,
GETDATE(),GETDATE(),'Admin','Admin')