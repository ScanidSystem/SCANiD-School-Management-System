
ALTER TABLE ptamaster ADD ID int identity(1,1) not null
GO

ALTER TABLE ptamaster
add CONSTRAINT pk_ptamaster_ID primary key(ID)
GO

ALTER TABLE ptamaster ADD academicyear VARCHAR(100) 
GO

ALTER TABLE ptamaster ADD isactive bit 
GO

ALTER TABLE ptamaster ADD createdon datetime 
GO

ALTER TABLE ptamaster ADD createdby varchar(50)
GO

ALTER TABLE ptamaster ADD lastupdatedon datetime 
GO

ALTER TABLE ptamaster ADD lastupdatedby varchar(50)
GO

UPDATE ptamaster set isactive = 1
GO