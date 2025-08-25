
ALTER TABLE stddivmapping
DROP CONSTRAINT pk_idst;

ALTER TABLE stddivmapping ADD ID int identity(1,1) not null
GO

ALTER TABLE stddivmapping
add CONSTRAINT pk_stddivmapping primary key(ID)
GO


ALTER TABLE stddivmapping ADD isactive bit
GO

ALTER TABLE stddivmapping ADD createdon datetime 
GO

ALTER TABLE stddivmapping ADD createdby varchar(50)
GO

ALTER TABLE stddivmapping ADD lastupdatedon datetime 
GO

ALTER TABLE stddivmapping ADD lastupdatedby varchar(50)
GO

UPDATE stddivmapping set isactive = 1
GO

