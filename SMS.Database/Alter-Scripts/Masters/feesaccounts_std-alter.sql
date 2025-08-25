
ALTER TABLE FeesAccounts_Std
DROP CONSTRAINT  FK__FeesAccou__Accou__693CA210;

ALTER TABLE FeesAccounts_Std ADD ID int identity(1,1) not null
GO

ALTER TABLE FeesAccounts_Std
add CONSTRAINT pk_FeesAccounts_ID primary key(ID)
GO

ALTER TABLE FeesAccounts_Std ADD isactive bit 
GO

ALTER TABLE FeesAccounts_Std ADD createdon datetime 
GO

ALTER TABLE FeesAccounts_Std ADD createdby varchar(50)
GO

ALTER TABLE FeesAccounts_Std ADD lastupdatedon datetime 
GO

ALTER TABLE FeesAccounts_Std ADD lastupdatedby varchar(50)
GO

UPDATE FeesAccounts_Std set isactive = 1
GO