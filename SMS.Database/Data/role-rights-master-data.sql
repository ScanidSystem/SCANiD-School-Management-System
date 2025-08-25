/*
 Pre-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be executed before the build script.	
 Use SQLCMD syntax to include a file in the pre-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the pre-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,1,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,2,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,3,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,4,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,5,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,6,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,7,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,8,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,9,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,10,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,11,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,12,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,13,1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [role_rights]
(roleid,rightid,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
(1,14,1,GETDATE(),'Admin',GETDATE(),'Admin')