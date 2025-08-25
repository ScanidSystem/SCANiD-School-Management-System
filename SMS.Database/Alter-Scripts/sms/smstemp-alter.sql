ALTER TABLE SMSTemp ADD templatename VARCHAR(200) 
GO

ALTER TABLE SMSTemp ADD isactive bit 
GO

ALTER TABLE SMSTemp ADD createdon datetime 
GO

ALTER TABLE SMSTemp ADD createdby varchar(50)
GO

ALTER TABLE SMSTemp ADD lastupdatedon datetime 
GO

ALTER TABLE SMSTemp ADD lastupdatedby varchar(50)
GO

UPDATE SMSTemp set isactive = 1
GO