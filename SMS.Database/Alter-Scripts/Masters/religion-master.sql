ALTER TABLE Religion
DROP CONSTRAINT  PK__Religion__6FD423B144A2C715;

ALTER TABLE Religion ADD ID int identity(1,1) not null
GO
ALTER TABLE Religion
add CONSTRAINT pk_Religion_ID primary key(ID)
GO

ALTER TABLE Religion ADD description varchar(100) 
GO

ALTER TABLE Religion ADD isactive bit
GO

ALTER TABLE Religion ADD createdon datetime 
GO

ALTER TABLE Religion ADD createdby varchar(50)
GO

ALTER TABLE Religion ADD lastupdatedon datetime 
GO

ALTER TABLE Religion ADD lastupdatedby varchar(50)
GO

UPDATE Religion set isactive = 1
GO