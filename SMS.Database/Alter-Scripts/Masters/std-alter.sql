
ALTER TABLE std ADD ID int identity(1,1) not null
GO
ALTER TABLE std
add CONSTRAINT pk_std_ID primary key(ID)
GO

ALTER TABLE std ADD description varchar(100) 
GO

ALTER TABLE std ADD isactive bit
GO

ALTER TABLE std ADD createdon datetime 
GO

ALTER TABLE std ADD createdby varchar(50)
GO

ALTER TABLE std ADD lastupdatedon datetime 
GO

ALTER TABLE std ADD lastupdatedby varchar(50)
GO

UPDATE std set isactive = 1
GO