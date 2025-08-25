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
INSERT INTO roles
(role,description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Super Admin','Super Admin',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO roles
(role,description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('School Principal','School Principal',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO roles
(role,description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('School Admin','School Admin',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO roles
(role,description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('School Teacher','School Teacher',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO roles
(role,description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('School Accountant','School Accountant',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO roles
(role,description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('School Staff','School Staff',1,GETDATE(),'Admin',GETDATE(),'Admin')