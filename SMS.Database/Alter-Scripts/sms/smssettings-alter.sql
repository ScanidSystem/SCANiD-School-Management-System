ALTER TABLE SmsSettings ADD ID int identity(1,1) not null
GO

ALTER TABLE SmsSettings
add CONSTRAINT pk_SmsSettings_ID primary key(ID)
GO

ALTER TABLE SmsSettings ADD isactive bit 
GO

ALTER TABLE SmsSettings ADD createdon datetime 
GO

ALTER TABLE SmsSettings ADD createdby varchar(50)
GO

ALTER TABLE SmsSettings ADD lastupdatedon datetime 
GO

ALTER TABLE SmsSettings ADD lastupdatedby varchar(50)
GO

UPDATE SmsSettings set isactive = 1
GO