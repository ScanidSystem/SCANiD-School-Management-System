
ALTER TABLE busnumber ADD id int identity(1,1) not null
GO

ALTER TABLE busnumber
add CONSTRAINT pk_busnumber_ID primary key(ID)
GO

ALTER TABLE busnumber ADD description VARCHAR(100) 
GO

ALTER TABLE busnumber ADD isactive bit 
GO

ALTER TABLE busnumber ADD createdon datetime 
GO

ALTER TABLE busnumber ADD createdby varchar(50)
GO

ALTER TABLE busnumber ADD lastupdatedon datetime 
GO

ALTER TABLE busnumber ADD lastupdatedby varchar(50)
GO

UPDATE busnumber set isactive = 1
