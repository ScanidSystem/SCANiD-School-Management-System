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
INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Masters','Masters',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Attendance','Attendance',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Students','Students',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Student Promotion','Student Promotion',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Student ID Cards','Student ID Cards',1,GETDATE(),'Admin',GETDATE(),'Admin')


INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Student Fees','Student Fees',1,GETDATE(),'Admin',GETDATE(),'Admin')


INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Staffs','Staffs',1,GETDATE(),'Admin',GETDATE(),'Admin')


INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Notifications','Notifications',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Access Management','Access Management',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Bonafide Certificates','Bonafide Certificates',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Leaving Certificate','Leaving Certificate',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Application Settings','Application Settings',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Exams','Exams',1,GETDATE(),'Admin',GETDATE(),'Admin')

INSERT INTO [rights]
([right],description,isactive,createdon,createdby,lastupdatedon,lastupdatedby)
VALUES
('Results','Results',1,GETDATE(),'Admin',GETDATE(),'Admin')