
ALTER TABLE FeesAccounts_Headers ADD ID int identity(1,1) not null
GO

ALTER TABLE FeesAccounts_Headers
add CONSTRAINT pk_FeesAccounts_Headers_ID primary key(ID)
GO

ALTER TABLE FeesAccounts_Headers ADD isactive bit 
GO

ALTER TABLE FeesAccounts_Headers ADD createdon datetime 
GO

ALTER TABLE FeesAccounts_Headers ADD createdby varchar(50)
GO

ALTER TABLE FeesAccounts_Headers ADD lastupdatedon datetime 
GO

ALTER TABLE FeesAccounts_Headers ADD lastupdatedby varchar(50)
GO

UPDATE FeesAccounts_Headers set isactive = 1
GO