
ALTER TABLE studentmaster ADD ID int identity(1,1) not null
GO
ALTER TABLE studentmaster
add CONSTRAINT pk_studentmaster_ID primary key(ID)
GO

ALTER TABLE studentmaster ADD whatsapp BIT 
GO

ALTER TABLE studentmaster ALTER COLUMN sms BIT
GO

ALTER TABLE studentmaster ALTER COLUMN isfourthchild BIT
GO

ALTER TABLE studentmaster ADD isactive bit 
GO

ALTER TABLE studentmaster ADD createdon datetime 
GO

ALTER TABLE studentmaster ADD createdby varchar(50)
GO

ALTER TABLE studentmaster ADD lastupdatedon datetime 
GO

ALTER TABLE studentmaster ADD lastupdatedby varchar(50)
GO

ALTER TABLE studentmaster 
ALTER COLUMN [PHOTOPATH] NVARCHAR(600)
GO

ALTER TABLE studentmaster 
ALTER COLUMN [webphotopath] NVARCHAR(600)
GO

UPDATE studentmaster set isactive = 1
GO