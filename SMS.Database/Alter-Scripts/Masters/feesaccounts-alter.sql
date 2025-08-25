
ALTER TABLE FineCategory
DROP CONSTRAINT FK__FineCateg__accou__6E01572D

ALTER TABLE FreeshipRules
DROP CONSTRAINT FK__FreeshipR__accou__6B24EA82

ALTER TABLE FeesAccounts_Headers
DROP CONSTRAINT FK__FeesAccou__Accou__6754599E


ALTER TABLE StudentFees
DROP CONSTRAINT FK__StudentFe__Accou__4F7CD00D


ALTER TABLE FeesAccounts
DROP CONSTRAINT  PK__FeesAcco__B7230834CC65B8E4;

ALTER TABLE FeesAccounts ADD ID int identity(1,1) not null
GO

ALTER TABLE FeesAccounts
add CONSTRAINT pk_FeesAcco_ID primary key(ID)
GO


ALTER TABLE FeesAccounts ADD isactive bit 
GO

ALTER TABLE FeesAccounts ADD createdon datetime 
GO

ALTER TABLE FeesAccounts ADD createdby varchar(50)
GO

ALTER TABLE FeesAccounts ADD lastupdatedon datetime 
GO

ALTER TABLE FeesAccounts ADD lastupdatedby varchar(50)
GO

UPDATE FeesAccounts set isactive = 1
GO