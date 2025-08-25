
ALTER TABLE FeeHeader ADD ID int identity(1,1) not null
GO

ALTER TABLE FeeHeader
add CONSTRAINT pk_FeeHeader_ID primary key(ID)
GO

ALTER TABLE FeeHeader ADD isactive bit 
GO

ALTER TABLE FeeHeader ADD createdon datetime 
GO

ALTER TABLE FeeHeader ADD createdby varchar(50)
GO

ALTER TABLE FeeHeader ADD lastupdatedon datetime 
GO

ALTER TABLE FeeHeader ADD lastupdatedby varchar(50)
GO

UPDATE FeeHeader set isactive = 1
GO